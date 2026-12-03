import { CAFE } from "../config.js";
import { cart } from "../core/cart.js";
import { formatMoney } from "../core/format.js";
import { logoSvg } from "./logo.js";
import { enableRipples } from "./ripple.js";
import { observeReveals } from "./reveal.js";
import { initCartSheet, openCart } from "./cartSheet.js";
import { createSheet } from "./sheet.js";
import { onStockChange } from "../core/stockFeed.js";
import { toast } from "./toast.js";
import { wireThemeToggle } from "./theme.js";
import { wireLanguageMenu } from "./languageMenu.js";
import { enableLiveValidation } from "./validation.js";
import { LANGUAGES, lang, setLanguage } from "../i18n/i18n.js";
import { t } from "../i18n/i18n.js";

const NAV = [
  { href: "index.html", label: t("Home"), icon: "home" },
  { href: "menu.html", label: t("Menu"), icon: "restaurant_menu" },
  { href: "reservations.html", label: t("Book a table"), icon: "event_seat" },
  { href: "contact.html", label: t("Contact"), icon: "forum" },
];

/**
 * Builds the parts every page shares: top app bar, mobile navigation, footer, cart and FAB.
 * Each page calls initLayout() once from its own script.
 */
export function initLayout({ page } = {}) {
  renderHeader(page);
  renderFooter();
  initCartSheet();
  renderFab();
  enableRipples();
  enableLiveValidation();
  observeReveals();
  watchScroll();
  watchStockForCart();
}

/** Keeps the cart in sync with live stock, and says so if something in it sells out. */
function watchStockForCart() {
  onStockChange((changes) => {
    for (const line of cart.applyStock(changes)) {
      toast(t("{name} just sold out. We've marked it in your order.", { name: line.name }), {
        type: "error",
        action: { label: t("View order"), onClick: () => openCart() },
      });
    }
  });
}

function renderHeader(page) {
  const header = document.querySelector("[data-layout='header']");
  const links = NAV.map(
    (item) =>
      `<a class="nav__link" href="${item.href}" ${item.href.startsWith(page) ? 'aria-current="page"' : ""}>${item.label}</a>`,
  ).join("");

  header.innerHTML = `
    <div class="container app-header__inner">
      <a class="brand" href="index.html" aria-label="${t("Cafebee home")}">
        ${logoSvg}<span class="brand__name">Cafe<b>bee</b></span>
      </a>
      <nav class="nav" aria-label="${t("Main")}">${links}</nav>
      <div class="app-header__actions">
        <a class="btn btn--sm btn--tonal" href="track.html">
          <span class="material-symbols-rounded" aria-hidden="true">receipt_long</span><span>${t("Track order")}</span>
        </a>
        <button class="icon-btn lang-btn" type="button" data-lang-menu>
          <span class="material-symbols-rounded" aria-hidden="true">translate</span><span data-lang-code data-i18n-skip>EN</span>
        </button>
        <button class="icon-btn" type="button" data-theme-toggle aria-label="${t("Switch theme")}">
          <span class="material-symbols-rounded" aria-hidden="true">dark_mode</span>
        </button>
        <button class="icon-btn" type="button" data-open-cart aria-label="${t("Open your order")}">
          <span class="material-symbols-rounded" aria-hidden="true">shopping_bag</span>
          <span class="badge" data-cart-count hidden>0</span>
        </button>
        <button class="icon-btn menu-toggle" type="button" aria-label="${t("Open navigation")}" aria-expanded="false">
          <span class="material-symbols-rounded" aria-hidden="true">menu</span>
        </button>
      </div>
    </div>`;

  const navSheet = createSheet({
    side: "left",
    title: `${logoSvg}<span class="brand__name" style="font-family:var(--font-display)">Cafe<b>bee</b></span>`,
    label: t("Navigation"),
    body: `<nav class="drawer-nav" aria-label="${t("Mobile")}">
      ${[...NAV, { href: "track.html", label: t("Track order"), icon: "receipt_long" }]
        .map(
          (item, i) => `<a href="${item.href}" style="--i:${i}" ${item.href.startsWith(page) ? 'aria-current="page"' : ""}>
            <span class="material-symbols-rounded" aria-hidden="true">${item.icon}</span>${item.label}</a>`,
        )
        .join("")}
    </nav>
    <div class="drawer-langs" role="group" aria-label="${t("Language")}">
      ${LANGUAGES.map((l) => `<button type="button" class="chip" data-drawer-lang="${l.code}" aria-pressed="${l.code === lang}" lang="${l.code}">${l.name}</button>`).join("")}
    </div>`,
  });
  navSheet.element.addEventListener("click", (event) => {
    const choice = event.target.closest("[data-drawer-lang]");
    if (choice && choice.dataset.drawerLang !== lang) setLanguage(choice.dataset.drawerLang);
  });

  const toggle = header.querySelector(".menu-toggle");
  toggle.addEventListener("click", () => navSheet.open(toggle));
  header.querySelector("[data-open-cart]").addEventListener("click", (e) => openCart(e.currentTarget));
  wireThemeToggle(header.querySelector("[data-theme-toggle]"));
  wireLanguageMenu(header.querySelector("[data-lang-menu]"));

  const badge = header.querySelector("[data-cart-count]");
  let lastCount = cart.count;
  const updateBadge = () => {
    badge.textContent = cart.count;
    badge.hidden = cart.count === 0;
    if (cart.count > lastCount) {
      badge.classList.remove("bump");
      void badge.offsetWidth; // restart the animation
      badge.classList.add("bump");
    }
    lastCount = cart.count;
  };
  cart.addEventListener("change", updateBadge);
  updateBadge();
}

function renderFooter() {
  const footer = document.querySelector("[data-layout='footer']");
  const year = new Date().getFullYear();
  footer.innerHTML = `
    <div class="container">
      <div class="footer-grid">
        <div>
          <a class="brand" href="index.html">${logoSvg}<span class="brand__name">Cafe<b>bee</b></span></a>
          <p style="margin-top:var(--space-3);max-width:32ch">${t("Specialty coffee & bakery. Coffee roasted with care, pastries baked every morning, and a cozy corner waiting for you.")}</p>
          <div class="socials">
            <a href="${CAFE.socials.instagram}" aria-label="Instagram" target="_blank" rel="noopener"><span class="material-symbols-rounded" aria-hidden="true">photo_camera</span></a>
            <a href="${CAFE.socials.facebook}" aria-label="Facebook" target="_blank" rel="noopener"><span class="material-symbols-rounded" aria-hidden="true">thumb_up</span></a>
            <a href="${CAFE.socials.tiktok}" aria-label="TikTok" target="_blank" rel="noopener"><span class="material-symbols-rounded" aria-hidden="true">music_note</span></a>
          </div>
        </div>
        <div>
          <h3>${t("Visit")}</h3>
          <ul>
            <li>${CAFE.address}</li>
            <li><a href="${CAFE.phoneHref}">${CAFE.phone}</a></li>
            <li><a href="mailto:${CAFE.email}">${CAFE.email}</a></li>
          </ul>
        </div>
        <div>
          <h3>${t("Hours")}</h3>
          <ul class="footer-hours">
            <li><span>${t("Every day")}</span><span>${CAFE.hours[1].opens}–${CAFE.hours[1].closes}</span></li>
            <li><span>${t("Kitchen")}</span><span>${t("until {time}", { time: "19:30" })}</span></li>
          </ul>
        </div>
        <div>
          <h3>${t("Explore")}</h3>
          <ul>
            ${NAV.map((n) => `<li><a href="${n.href}">${n.label}</a></li>`).join("")}
            <li><a href="track.html">${t("Track order")}</a></li>
          </ul>
        </div>
      </div>
      <div class="footer-bottom">
        <span>${t("© {year} Cafebee. All rights reserved.", { year })}</span>
        <span>${t("Photos from")} <a href="https://unsplash.com" target="_blank" rel="noopener">Unsplash</a> · <a href="admin.html">${t("Staff")}</a></span>
      </div>
    </div>`;
}

function renderFab() {
  const fab = document.createElement("button");
  fab.type = "button";
  fab.className = "fab";
  fab.setAttribute("data-open-cart", "");
  fab.innerHTML = `<span class="material-symbols-rounded icon-filled" aria-hidden="true">shopping_bag</span>
    <span data-fab-label>${t("View order")}</span><span class="badge" data-fab-count>0</span>`;
  fab.addEventListener("click", () => openCart(fab));
  document.body.append(fab);

  const update = () => {
    fab.hidden = cart.isEmpty || document.body.dataset.cartOpen === "true";
    fab.querySelector("[data-fab-label]").textContent = t("View order · {total}", { total: formatMoney(cart.total) });
    fab.querySelector("[data-fab-count]").textContent = cart.count;
  };
  cart.addEventListener("change", update);
  document.addEventListener("cart:toggle", update);
  update();
}

function watchScroll() {
  const header = document.querySelector(".app-header");
  const onScroll = () => header.classList.toggle("is-scrolled", window.scrollY > 8);
  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();
}
