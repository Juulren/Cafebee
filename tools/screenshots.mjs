#!/usr/bin/env node
/**
 * Takes the README screenshots with a headless Chromium browser (Edge or Chrome) already on the PC.
 * No npm packages: it talks to the browser over the Chrome DevTools Protocol with Node's built-in WebSocket.
 *
 * Usage (with the app running on http://localhost:5080):
 *   node tools/screenshots.mjs                      # all shots into docs/screenshots
 *   node tools/screenshots.mjs --only home,menu     # some shots
 *   node tools/screenshots.mjs --out some/folder
 *   node tools/screenshots.mjs --lang es            # Spanish; also lists any untranslated text
 *
 * Staff pages sign in with the key in the CAFEBEE_ADMIN_KEY environment variable
 * (defaults to the local development key). The key never appears in the screenshots.
 */
import { spawn } from "node:child_process";
import { mkdirSync, writeFileSync, existsSync, mkdtempSync } from "node:fs";
import { tmpdir } from "node:os";
import { join, resolve } from "node:path";

const args = Object.fromEntries(
  process.argv.slice(2).reduce((pairs, arg, i, all) => (arg.startsWith("--") ? [...pairs, [arg.slice(2), all[i + 1]]] : pairs), []),
);
const BASE = args.base ?? "http://localhost:5080";
const OUT = resolve(args.out ?? "docs/screenshots");
const ONLY = args.only ? new Set(args.only.split(",")) : null;
const ADMIN_KEY = process.env.CAFEBEE_ADMIN_KEY ?? "cafebee-admin-2026";
const LANG = args.lang ?? "en";
const PORT = 9333;

const DESKTOP = { width: 1440, height: 900, mobile: false };
const PHONE = { width: 390, height: 844, mobile: true };

/** Each shot: a page, a size, a theme, and optional steps to run before the picture. */
const SHOTS = [
  { name: "home", path: "/", viewport: DESKTOP },
  { name: "home-dark", path: "/", viewport: DESKTOP, theme: "dark" },
  { name: "menu", path: "/menu.html", viewport: DESKTOP, scroll: 330 },
  { name: "menu-dark", path: "/menu.html", viewport: DESKTOP, theme: "dark", scroll: 330 },
  { name: "item-dialog", path: "/menu.html?item=48", viewport: DESKTOP },
  {
    name: "cart", path: "/menu.html", viewport: DESKTOP, scroll: 330,
    script: `
      localStorage.setItem("cafebee.cart.v1", JSON.stringify([
        { id: 6, name: "Honey Bee Latte", price: 4.8, quantity: 2, stock: 60, isAvailable: true, imageUrl: "https://images.unsplash.com/photo-1541167760496-1628856ab772?auto=format&fit=crop&w=800&q=80" },
        { id: 48, name: "Honey Cake", price: 6.8, quantity: 1, stock: 4, isAvailable: true, imageUrl: "https://images.unsplash.com/photo-1571115177098-24ec42ed204d?auto=format&fit=crop&w=800&q=80" }
      ]));`,
    after: `document.querySelector("[data-open-cart]").click();`,
  },
  { name: "track", path: "/track.html", viewport: DESKTOP, after: "trackFirstOrder" },
  { name: "reservations", path: "/reservations.html", viewport: DESKTOP, scroll: 380 },
  { name: "mobile-menu", path: "/menu.html", viewport: PHONE, scroll: 250 },
  { name: "mobile-menu-dark", path: "/menu.html", viewport: PHONE, theme: "dark", scroll: 250 },
  { name: "admin-login", path: "/admin.html", viewport: DESKTOP, signOut: true },
  { name: "admin-overview", path: "/admin.html#overview", viewport: DESKTOP, admin: true },
  { name: "admin-overview-dark", path: "/admin.html#overview", viewport: DESKTOP, admin: true, theme: "dark" },
  { name: "admin-orders", path: "/admin.html#orders", viewport: DESKTOP, admin: true },
  { name: "admin-menu", path: "/admin.html#menu", viewport: DESKTOP, admin: true },
  { name: "admin-bookings", path: "/admin.html#reservations", viewport: DESKTOP, admin: true },
];

// ---------------------------------------------------------------------------

const browserPath = [
  process.env.BROWSER,
  "C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe",
  "C:/Program Files/Microsoft/Edge/Application/msedge.exe",
  "C:/Program Files/Google/Chrome/Application/chrome.exe",
  "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome",
  "/usr/bin/google-chrome",
  "/usr/bin/chromium",
].find((p) => p && existsSync(p));
if (!browserPath) throw new Error("No Edge/Chrome found. Set BROWSER=/path/to/chrome");

mkdirSync(OUT, { recursive: true });
const profile = mkdtempSync(join(tmpdir(), "cafebee-shots-"));
const browser = spawn(browserPath, [
  "--headless=new", `--remote-debugging-port=${PORT}`, `--user-data-dir=${profile}`,
  "--hide-scrollbars", "--no-first-run", "--no-default-browser-check", "about:blank",
], { stdio: "ignore" });

const sleep = (ms) => new Promise((r) => setTimeout(r, ms));

async function connect() {
  for (let i = 0; i < 50; i++) {
    try {
      const target = await (await fetch(`http://127.0.0.1:${PORT}/json/new?about:blank`, { method: "PUT" })).json();
      return target.webSocketDebuggerUrl;
    } catch {
      await sleep(200);
    }
  }
  throw new Error("Browser didn't start");
}

function cdp(url) {
  const ws = new WebSocket(url);
  let id = 0;
  const pending = new Map();
  const waiters = [];
  ws.onmessage = ({ data }) => {
    const msg = JSON.parse(data);
    if (msg.id && pending.has(msg.id)) {
      const { resolve, reject } = pending.get(msg.id);
      pending.delete(msg.id);
      msg.error ? reject(new Error(msg.error.message)) : resolve(msg.result);
    } else if (msg.method) {
      waiters.filter((w) => w.method === msg.method).forEach((w) => w.resolve(msg.params));
    }
  };
  return new Promise((ready) => {
    ws.onopen = () =>
      ready({
        send: (method, params = {}) =>
          new Promise((resolve, reject) => {
            pending.set(++id, { resolve, reject });
            ws.send(JSON.stringify({ id, method, params }));
          }),
        once: (method) => new Promise((resolve) => waiters.push({ method, resolve })),
        close: () => ws.close(),
      });
  });
}

const page = await cdp(await connect());
await page.send("Page.enable");
await page.send("Runtime.enable");
const evaluate = async (expression) =>
  (await page.send("Runtime.evaluate", { expression, awaitPromise: true, returnByValue: true })).result?.value;

async function open(path) {
  // A unique query string forces a real page load even when only the #hash changes
  // (admin.html -> admin.html#overview), which would otherwise never fire "load".
  const [pathPart, hash = ""] = path.split("#");
  const url = `${BASE}${pathPart}${pathPart.includes("?") ? "&" : "?"}shot=${Date.now()}${hash ? `#${hash}` : ""}`;
  const loaded = page.once("Page.loadEventFired");
  await page.send("Page.navigate", { url });
  await loaded;
}

// Start on the site so localStorage/sessionStorage belong to it.
await open("/");

for (const shot of SHOTS) {
  if (ONLY && !ONLY.has(shot.name)) continue;
  const { width, height, mobile } = shot.viewport;
  await page.send("Emulation.setDeviceMetricsOverride", { width, height, deviceScaleFactor: 1, mobile });
  await page.send("Emulation.setEmulatedMedia", { features: [{ name: "prefers-reduced-motion", value: "reduce" }] });

  await evaluate(`
    localStorage.setItem("cafebee.theme", ${JSON.stringify(shot.theme ?? "light")});
    localStorage.setItem("cafebee.lang", ${JSON.stringify(LANG)});
    localStorage.removeItem("cafebee.cart.v1");
    ${shot.signOut ? `sessionStorage.removeItem("cafebee.adminKey");` : ""}
    ${shot.admin ? `sessionStorage.setItem("cafebee.adminKey", ${JSON.stringify(ADMIN_KEY)});` : ""}
    ${shot.script ?? ""}
    true`);

  await open(shot.path);
  await sleep(2500); // API data, fonts and images

  if (shot.after === "trackFirstOrder") {
    // Track the most recent order placed from this browser, or the first seeded one.
    await evaluate(`(async () => {
      const r = await fetch("/api/orders", { headers: { "X-Admin-Key": ${JSON.stringify(ADMIN_KEY)} } });
      const orders = r.ok ? await r.json() : [];
      const pick = orders.find(o => o.status === "Preparing") ?? orders[0];
      if (pick) { const f = document.querySelector("[data-track-form]"); f.elements.code.value = pick.trackingCode; f.requestSubmit(); }
    })()`);
    await sleep(1500);
  } else if (shot.after) {
    await evaluate(shot.after);
    await sleep(900);
  }
  if (shot.scroll) {
    await evaluate(`window.scrollTo(0, ${shot.scroll})`);
    await sleep(900);
  }

  const { data } = await page.send("Page.captureScreenshot", { format: "png" });
  const file = LANG === "en" ? `${shot.name}.png` : `${shot.name}-${LANG}.png`;
  writeFileSync(join(OUT, file), Buffer.from(data, "base64"));
  const missing = LANG === "en" ? [] : await evaluate(`[...(window.__i18nMissing ?? [])]`);
  console.log(`saved ${file}${missing?.length ? `  (untranslated: ${JSON.stringify(missing)})` : ""}`);
}

// Leave the browser signed out.
await evaluate(`sessionStorage.removeItem("cafebee.adminKey"); true`);
page.close();
browser.kill();
