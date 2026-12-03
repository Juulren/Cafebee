#!/usr/bin/env node
/**
 * Finds every interface string in the frontend and checks each language file has it.
 *
 *   node tools/i18n-check.mjs            # report missing/unused strings for every language
 *   node tools/i18n-check.mjs --keys     # print all strings as JSON (to start a new language)
 *
 * Strings come from: text and common attributes in the HTML pages, elements marked
 * data-i18n-html, every t("…") call in the JavaScript, data-error messages, and the
 * labels/hints of staff form fields (translated by js/admin/formDialog.js).
 * Exits with code 1 when something is missing, so CI can run it.
 */
import { readFileSync, readdirSync, statSync } from "node:fs";
import { join, relative } from "node:path";
import { pathToFileURL, fileURLToPath } from "node:url";

const ROOT = fileURLToPath(new URL("../frontend/", import.meta.url));
const I18N = join(ROOT, "js", "i18n");

// Strings passed to t() through a variable, which a scan can't see.
const DYNAMIC = [
  // Order and reservation statuses (t(order.status))
  "Pending", "Preparing", "Ready", "Completed", "Cancelled", "Confirmed",
  // Reservation filter chips (t(f))
  "Upcoming", "All",
  // Weather (t(code.label) in js/services/weather.js)
  "Clear sky", "Partly cloudy", "Foggy", "Drizzle", "Rain", "Snow", "Showers", "Thunderstorm",
];

const collapse = (s) => s.replace(/\s+/g, " ").trim();
const hasLetters = (s) => /[A-Za-z]/.test(s);
const unescapeJs = (s) => s.replace(/\\(["'\\`])/g, "$1").replace(/\\n/g, "\n");

function walk(dir) {
  return readdirSync(dir).flatMap((name) => {
    const path = join(dir, name);
    return statSync(path).isDirectory() ? walk(path) : [path];
  });
}

const keys = new Map(); // key -> first place it was found
const add = (key, where) => {
  key = collapse(key);
  if (key && hasLetters(key) && !keys.has(key)) keys.set(key, where);
};

// ---- HTML pages ----
for (const file of readdirSync(ROOT).filter((f) => f.endsWith(".html"))) {
  let html = readFileSync(join(ROOT, file), "utf8");
  const where = file;
  html = html.replace(/<script[\s\S]*?<\/script>/g, "").replace(/<style[\s\S]*?<\/style>/g, "");

  const title = html.match(/<title>([^<]*)<\/title>/);
  if (title) add(title[1], where);
  const description = html.match(/<meta name="description" content="([^"]*)"/);
  if (description) add(description[1], where);

  // Whole sentences with inline markup
  html = html.replace(/<(\w+)([^>]*\sdata-i18n-html[^>]*)>([\s\S]*?)<\/\1>/g, (m, tag, attrs, inner) => {
    add(inner, where);
    return "";
  });

  for (const [, , value] of html.matchAll(/\s(placeholder|aria-label|title|alt|data-error)="([^"]*)"/g)) add(value, where);

  html = html
    .replace(/<span class="material-symbols-rounded[^"]*"[^>]*>[^<]*<\/span>/g, "")
    .replace(/<code>[\s\S]*?<\/code>/g, "")
    .replace(/<[^>]*data-i18n-skip[^>]*>[\s\S]*?<\/[^>]+>/g, "")
    .replace(/<head>[\s\S]*?<\/head>/, "");
  for (const [, text] of html.matchAll(/>([^<>]+)</g)) add(text, where);
}

// ---- JavaScript ----
for (const file of walk(join(ROOT, "js")).filter((f) => f.endsWith(".js") && !f.startsWith(I18N))) {
  const js = readFileSync(file, "utf8");
  const where = relative(ROOT, file).replaceAll("\\", "/");
  for (const [, text] of js.matchAll(/\bt\("((?:[^"\\]|\\.)*)"/g)) add(unescapeJs(text), where);
  for (const [, text] of js.matchAll(/data-error="([^"$]+)"/g)) add(text, where);
  // Validation rule messages (js/ui/validation.js), translated with t(rule.message)
  if (where.endsWith("validation.js")) for (const [, text] of js.matchAll(/\bmessage: "([^"]+)"/g)) add(text, where);
  if (where.startsWith("js/admin/")) {
    // Staff form fields: formDialog.js translates these unless the field is marked raw.
    for (const [line] of js.matchAll(/^.*\bname: "[^"]+".*$/gm)) {
      if (/\braw: true/.test(line)) continue;
      for (const [, , text] of line.matchAll(/\b(label|hint|error|placeholder): "([^"]+)"/g)) add(text, where);
    }
  }
}
DYNAMIC.forEach((k) => add(k, "dynamic"));

// Brand and other text that is never translated
["Cafe", "bee", "Cafebee", "Instagram", "Facebook", "TikTok", "@cafebee", "Unsplash", "EN"].forEach((k) => keys.delete(k));

// ---- Report ----
if (process.argv.includes("--keys")) {
  console.log(JSON.stringify([...keys.keys()], null, 2));
  process.exit(0);
}

let failed = false;
for (const file of readdirSync(I18N).filter((f) => /^[a-z]{2}\.js$/.test(f))) {
  const dictionary = (await import(pathToFileURL(join(I18N, file)).href)).default;
  const missing = [...keys.keys()].filter((k) => !(k in dictionary));
  const unused = Object.keys(dictionary).filter((k) => !keys.has(k));
  const badPlaceholders = [...keys.keys()].filter((k) => {
    if (!(k in dictionary)) return false;
    const want = (k.match(/\{\w+\}/g) ?? []).sort().join();
    const got = (dictionary[k].match(/\{\w+\}/g) ?? []).sort().join();
    return want !== got;
  });
  console.log(`${file}: ${keys.size - missing.length}/${keys.size} translated, ${unused.length} unused, ${badPlaceholders.length} placeholder mismatches`);
  missing.forEach((k) => console.log(`  missing: ${JSON.stringify(k)}  (${keys.get(k)})`));
  badPlaceholders.forEach((k) => console.log(`  placeholders differ: ${JSON.stringify(k)}`));
  if (process.argv.includes("--unused")) unused.forEach((k) => console.log(`  unused: ${JSON.stringify(k)}`));
  if (missing.length || badPlaceholders.length) failed = true;
}
process.exit(failed ? 1 : 0);
