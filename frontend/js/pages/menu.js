import { categoriesApi, menuApi } from "../core/api.js";
import { escapeHtml } from "../core/format.js";
import { initLayout } from "../ui/layout.js";
import { renderMenuCard, renderSkeletonCards, wireMenuCards, applyStockToCards } from "../ui/menuCard.js";
import { onStockChange, onStockStatus } from "../core/stockFeed.js";
import { openItemDialog } from "../ui/itemDialog.js";
import { t } from "../i18n/i18n.js";

initLayout({ page: "menu" });

const els = {
  menu: document.querySelector("[data-menu]"),
  chips: document.querySelector("[data-chips]"),
  search: document.querySelector("[data-search]"),
  vegan: document.querySelector("[data-vegan]"),
  status: document.querySelector("[data-results-status]"),
};

// Filters live in the URL so a filtered menu can be shared or bookmarked.
const params = new URLSearchParams(location.search);
const state = {
  categoryId: params.get("category") ? Number(params.get("category")) : null,
  search: params.get("search") ?? "",
  veganOnly: params.get("vegan") === "true",
};

let categories = [];
let items = [];
const itemsById = new Map();

els.search.value = state.search;
els.vegan.checked = state.veganOnly;
els.menu.innerHTML = `<div class="grid grid--cards" style="padding-top:var(--space-6)">${renderSkeletonCards(8)}</div>`;

load();

async function load() {
  try {
    [categories, items] = await Promise.all([categoriesApi.list(), menuApi.list()]);
    items.forEach((item) => itemsById.set(item.id, item));
    renderChips();
    render(false);
    wireMenuCards(els.menu, (id) => itemsById.get(id));
    openLinkedItem();
    onStockChange((changes) => {
      const changed = applyStockToCards(els.menu, itemsById, changes);
      // A sold-out item can disappear from "vegan only"-style filters later; for now just refresh counts.
      if (changed.length) els.status.textContent = changed.map((i) => `${i.name}: ${i.isAvailable ? t("{count} left", { count: i.stock }) : t("Sold out")}`).join(", ");
    });
  } catch (error) {
    els.menu.innerHTML = `<div class="empty-state">
      <span class="material-symbols-rounded" aria-hidden="true">cloud_off</span>
      <h3>${t("The menu didn't load")}</h3><p>${escapeHtml(error.message)}</p>
      <button class="btn btn--tonal" type="button" data-reload>${t("Try again")}</button></div>`;
    els.menu.querySelector("[data-reload]").addEventListener("click", () => location.reload());
  }
}

function renderChips() {
  const chip = (id, label, icon) => `
    <button class="chip" type="button" data-category="${id ?? ""}" aria-pressed="${state.categoryId === id}">
      <span class="material-symbols-rounded" aria-hidden="true">${icon}</span>${escapeHtml(label)}
    </button>`;
  els.chips.innerHTML =
    chip(null, t("All"), "apps") + categories.map((c) => chip(c.id, c.name, c.icon)).join("");
}

function filteredItems() {
  const term = state.search.trim().toLowerCase();
  return items.filter(
    (item) =>
      (state.categoryId === null || item.categoryId === state.categoryId) &&
      (!state.veganOnly || item.isVegan) &&
      (!term || item.name.toLowerCase().includes(term) || item.description.toLowerCase().includes(term)),
  );
}

/** Renders the grid. Uses the View Transitions API (when available) for a smooth cross-fade. */
function render(animate = true) {
  const update = () => {
    const visible = filteredItems();
    els.status.textContent = t("{count} items shown", { count: visible.length });

    if (!visible.length) {
      els.menu.innerHTML = `<div class="empty-state">
        <span class="material-symbols-rounded" aria-hidden="true">search_off</span>
        <h3>${t("Nothing matches that")}</h3>
        <p>${t("Try another word or clear the filters.")}</p>
        <button class="btn btn--tonal" type="button" data-clear>${t("Clear filters")}</button></div>`;
      return;
    }

    // "All" with no search: one section per category. Otherwise: a single grid.
    const grouped = state.categoryId === null && !state.search.trim();
    if (grouped) {
      let index = 0;
      els.menu.innerHTML = categories
        .map((category) => {
          const inCategory = visible.filter((i) => i.categoryId === category.id);
          if (!inCategory.length) return "";
          return `
            <section class="menu-section" aria-labelledby="cat-${category.id}">
              <div class="menu-section__head">
                <span class="material-symbols-rounded" aria-hidden="true">${escapeHtml(category.icon)}</span>
                <div><h2 id="cat-${category.id}">${escapeHtml(category.name)}</h2><p>${escapeHtml(category.description)}</p></div>
              </div>
              <div class="grid grid--cards">${inCategory.map((item) => renderMenuCard(item, index++ % 8)).join("")}</div>
            </section>`;
        })
        .join("");
    } else {
      els.menu.innerHTML = `<div class="grid grid--cards" style="padding-top:var(--space-6)">
        ${visible.map((item, i) => renderMenuCard(item, i)).join("")}</div>`;
    }
  };

  if (animate && document.startViewTransition && !matchMedia("(prefers-reduced-motion: reduce)").matches) {
    const transition = document.startViewTransition(update);
    // If the browser skips the animation (e.g. a page transition is still running), the DOM still updates.
    transition.ready.catch(() => {});
    transition.finished.catch(() => {});
  } else {
    update();
  }
  syncUrl();
}

function syncUrl() {
  const next = new URLSearchParams();
  if (state.categoryId !== null) next.set("category", state.categoryId);
  if (state.search.trim()) next.set("search", state.search.trim());
  if (state.veganOnly) next.set("vegan", "true");
  const qs = next.toString();
  history.replaceState(null, "", qs ? `?${qs}` : location.pathname);
}

/** menu.html?item=6 opens that item's details (used by links from other pages). */
function openLinkedItem() {
  const id = Number(params.get("item"));
  if (id && itemsById.has(id)) openItemDialog(itemsById.get(id));
}

// --- Events ---
els.chips.addEventListener("click", (event) => {
  const chip = event.target.closest("[data-category]");
  if (!chip) return;
  state.categoryId = chip.dataset.category ? Number(chip.dataset.category) : null;
  els.chips.querySelectorAll(".chip").forEach((c) => c.setAttribute("aria-pressed", String(c === chip)));
  chip.scrollIntoView({ inline: "center", block: "nearest", behavior: "smooth" });
  render();
  window.scrollTo({ top: els.menu.offsetTop - 200, behavior: "smooth" });
});

let searchTimer;
els.search.addEventListener("input", () => {
  clearTimeout(searchTimer);
  searchTimer = setTimeout(() => {
    state.search = els.search.value;
    render();
  }, 200);
});

els.vegan.addEventListener("change", () => {
  state.veganOnly = els.vegan.checked;
  render();
});

els.menu.addEventListener("click", (event) => {
  if (!event.target.closest("[data-clear]")) return;
  state.categoryId = null;
  state.search = "";
  state.veganOnly = false;
  els.search.value = "";
  els.vegan.checked = false;
  renderChips();
  render();
});

// "Live" badge next to the search box: shows the stock connection is up.
const live = document.querySelector("[data-live]");
onStockStatus((status) => {
  live.dataset.status = status;
  live.querySelector("[data-live-text]").textContent =
    status === "live" ? t("Live stock") : status === "reconnecting" ? t("Reconnecting…") : t("Connecting…");
});
