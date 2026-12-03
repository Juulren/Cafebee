import { ApiError } from "../core/http.js";
import { session, verifyKey, adminApi } from "../admin/session.js";
import { overviewView } from "../admin/views/overview.js";
import { ordersView } from "../admin/views/orders.js";
import { reservationsView } from "../admin/views/reservations.js";
import { menuView } from "../admin/views/menu.js";
import { categoriesView } from "../admin/views/categories.js";
import { reviewsView } from "../admin/views/reviews.js";
import { messagesView } from "../admin/views/messages.js";
import { logoSvg } from "../ui/logo.js";
import { enableRipples } from "../ui/ripple.js";
import { toast, toastError } from "../ui/toast.js";
import { showErrors, validateLocally, withLoading, enableLiveValidation } from "../ui/forms.js";
import { wireThemeToggle } from "../ui/theme.js";
import { wireLanguageMenu } from "../ui/languageMenu.js";
import { t } from "../i18n/i18n.js";

/**
 * Staff dashboard. Each section is a "view" object with { id, label, icon, render(container) }.
 * To add a section, write a new view and add it to this list. Nothing else changes.
 */
const VIEWS = [overviewView, ordersView, reservationsView, menuView, categoriesView, reviewsView, messagesView];

/** Which rail badge shows which number from /api/stats. */
const BADGES = {
  orders: (s) => s.activeOrders,
  reservations: (s) => s.pendingReservations,
  reviews: (s) => s.pendingReviews,
  messages: (s) => s.unreadMessages,
};

const els = {
  login: document.querySelector("[data-login]"),
  app: document.querySelector("[data-app]"),
  rail: document.querySelector("[data-rail]"),
  title: document.querySelector("[data-title]"),
  actions: document.querySelector("[data-actions]"),
  content: document.querySelector("[data-content]"),
};

let refreshTimer;
let badgeTimer;
let currentViewId = null;

enableRipples(".btn, .icon-btn, .chip, .rail__item");
enableLiveValidation();
wireThemeToggle(document.querySelector("[data-login-theme]"));
wireLanguageMenu(document.querySelector("[data-login-lang]"));
document.querySelectorAll("[data-logo]").forEach((el) => (el.innerHTML = logoSvg));

// API errors anywhere in the dashboard end up here.
window.addEventListener("unhandledrejection", (event) => {
  event.preventDefault();
  handleError(event.reason);
});

if (session.key) showApp();
else showLogin();

// ---------- Sign in ----------
function showLogin() {
  els.app.hidden = true;
  els.login.hidden = false;
  clearInterval(badgeTimer);
  clearTimeout(refreshTimer);
  const form = els.login.querySelector("form");
  form.elements.key.focus();
}

els.login.querySelector("form").addEventListener("submit", (event) => {
  event.preventDefault();
  const form = event.currentTarget;
  if (!validateLocally(form)) return;
  const key = form.elements.key.value.trim();
  withLoading(form.querySelector("[type=submit]"), async () => {
    try {
      await verifyKey(key);
      session.save(key);
      form.reset();
      showApp();
      toast(t("Welcome back!"), { icon: "waving_hand" });
    } catch (error) {
      if (error.status === 401) error.message = t("That key isn't right. Please check it and try again.");
      showErrors(form, error);
    }
  });
});

function signOut() {
  session.clear();
  location.hash = "";
  showLogin();
}

// ---------- App shell ----------
function showApp() {
  els.login.hidden = true;
  els.app.hidden = false;
  renderRail();
  route();
  refreshBadges();
  clearInterval(badgeTimer);
  badgeTimer = setInterval(refreshBadges, 30000);
}

function renderRail() {
  els.rail.innerHTML = `
    <a href="index.html" title="${t("Open the website")}" aria-label="${t("Open the website")}" data-logo>${logoSvg}</a>
    ${VIEWS.map(
      (v) => `<button class="rail__item" type="button" data-view="${v.id}">
        <span class="rail__icon"><span class="material-symbols-rounded" aria-hidden="true">${v.icon}</span>
        <span class="badge" data-badge="${v.id}" hidden>0</span></span>${v.label}</button>`,
    ).join("")}
    <span class="rail__spacer"></span>
    <button class="rail__item" type="button" data-rail-lang><span class="rail__icon"><span class="material-symbols-rounded" aria-hidden="true">translate</span></span><span data-lang-code data-i18n-skip>EN</span></button>
    <button class="rail__item" type="button" data-theme-toggle><span class="rail__icon"><span class="material-symbols-rounded" aria-hidden="true">dark_mode</span></span>${t("Theme")}</button>
    <button class="rail__item" type="button" data-signout><span class="rail__icon"><span class="material-symbols-rounded" aria-hidden="true">logout</span></span>${t("Sign out")}</button>`;

  wireThemeToggle(els.rail.querySelector("[data-theme-toggle]"));
  wireLanguageMenu(els.rail.querySelector("[data-rail-lang]"), { placement: matchMedia("(max-width: 760px)").matches ? "above" : "side" });
  els.rail.addEventListener("click", (event) => {
    const item = event.target.closest("[data-view]");
    if (item) location.hash = item.dataset.view;
    if (event.target.closest("[data-signout]")) signOut();
  });
}

window.addEventListener("hashchange", () => {
  if (session.key) route();
});

async function route() {
  clearTimeout(refreshTimer);
  const id = location.hash.slice(1) || "overview";
  const view = VIEWS.find((v) => v.id === id) ?? overviewView;
  currentViewId = view.id;

  els.rail.querySelectorAll("[data-view]").forEach((item) => item.removeAttribute("aria-current"));
  els.rail.querySelector(`[data-view="${view.id}"]`)?.setAttribute("aria-current", "page");
  els.title.textContent = view.label;
  document.title = `${view.label} · ${t("Cafebee staff")}`;

  const refresh = () => loadView(view);
  els.actions.innerHTML = `
    <button class="btn btn--tonal" type="button" data-refresh><span class="material-symbols-rounded" aria-hidden="true">refresh</span><span>${t("Refresh")}</span></button>
    ${view.primaryAction ? `<button class="btn btn--primary" type="button" data-primary><span class="material-symbols-rounded" aria-hidden="true">${view.primaryAction.icon}</span><span>${view.primaryAction.label}</span></button>` : ""}`;
  els.actions.querySelector("[data-refresh]").onclick = refresh;
  if (view.primaryAction) els.actions.querySelector("[data-primary]").onclick = () => view.primaryAction.run(refresh);

  els.content.innerHTML = `<div style="display:grid;place-items:center;padding:80px"><div class="spinner" role="status" aria-label="${t("Loading")}"></div></div>`;
  await loadView(view);
}

async function loadView(view) {
  clearTimeout(refreshTimer);
  const panel = document.createElement("div");
  panel.className = "panel";
  try {
    await view.render(panel);
    // Only swap if the user hasn't moved to another section while this one was loading.
    if (currentViewId === view.id) els.content.replaceChildren(panel);
    refreshBadges();
  } catch (error) {
    handleError(error);
    els.content.innerHTML = `<div class="empty-state"><span class="material-symbols-rounded" aria-hidden="true">cloud_off</span>
      <h3>${t("Couldn't load {section}", { section: view.label.toLowerCase() })}</h3><p>${error.message ?? ""}</p></div>`;
  }
  if (view.refreshEvery && currentViewId === view.id) {
    refreshTimer = setTimeout(() => {
      // Don't refresh under an open dialog.
      if (!document.querySelector("dialog[open]")) loadView(view);
      else refreshTimer = setTimeout(() => loadView(view), view.refreshEvery);
    }, view.refreshEvery);
  }
}

async function refreshBadges() {
  try {
    const stats = await adminApi.stats();
    for (const [id, pick] of Object.entries(BADGES)) {
      const badge = els.rail.querySelector(`[data-badge="${id}"]`);
      if (!badge) continue;
      const count = pick(stats);
      badge.textContent = count > 99 ? "99+" : count;
      badge.hidden = count === 0;
    }
  } catch (error) {
    handleError(error);
  }
}

function handleError(error) {
  if (error instanceof ApiError && error.status === 401) {
    toast(t("Your session ended. Please sign in again."), { type: "error" });
    signOut();
    return;
  }
  toastError(error);
}
