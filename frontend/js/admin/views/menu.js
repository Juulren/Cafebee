import { adminApi } from "../session.js";
import { escapeHtml, formatMoney } from "../../core/format.js";
import { openFormDialog } from "../formDialog.js";
import { confirmDialog } from "../../ui/dialog.js";
import { toast } from "../../ui/toast.js";
import { onStockChange, describeStock } from "../../core/stockFeed.js";
import { translationFields, translationValues, readTranslations } from "../translations.js";
import { t } from "../../i18n/i18n.js";

// Live stock: updates whatever stock cells are on screen, without reloading the table.
onStockChange((changes) => {
  for (const change of changes) {
    const row = document.querySelector(`tr[data-stock-row="${change.id}"]`);
    if (!row) continue;
    const cell = row.querySelector("[data-stock-cell]");
    if (cell.dataset.value === `${change.stock}/${change.isAvailable}`) continue;
    cell.outerHTML = stockCell(change);
    row.querySelector('[data-toggle="isAvailable"]').checked = change.isAvailable;
  }
});

let search = "";
let categoryId = "";

export const menuView = {
  id: "menu",
  label: t("Menu"),
  icon: "restaurant_menu",
  primaryAction: { label: t("New item"), icon: "add", run: (refresh) => editItem(null, refresh) },

  async render(container) {
    const [items, categories] = await Promise.all([adminApi.menu.list(), adminApi.categories.list()]);
    const term = search.toLowerCase();
    const visible = items.filter(
      (i) => (!categoryId || i.categoryId === Number(categoryId)) && (!term || i.name.toLowerCase().includes(term)),
    );

    container.innerHTML = `
      <div class="panel-toolbar">
        <label class="search" style="max-width:320px">
          <span class="material-symbols-rounded" aria-hidden="true">search</span>
          <span class="visually-hidden">${t("Search items")}</span>
          <input type="search" placeholder="${t("Search items")}" value="${escapeHtml(search)}" data-search maxlength="60">
        </label>
        <select class="field__input" data-category style="min-height:48px;padding-top:0;padding-bottom:0;max-width:240px;border-radius:var(--r-full)" aria-label="${t("Filter by category")}">
          <option value="">${t("All categories")}</option>
          ${categories.map((c) => `<option value="${c.id}" ${String(c.id) === categoryId ? "selected" : ""}>${escapeHtml(c.name)} (${c.itemCount})</option>`).join("")}
        </select>
      </div>
      <div class="table-wrap"><table class="data-table">
        <thead><tr><th></th><th>${t("Item")}</th><th>${t("Category")}</th><th class="num">${t("Price")}</th><th>${t("Stock")}</th><th>${t("Available")}</th><th>${t("Featured")}</th><th class="actions">${t("Actions")}</th></tr></thead>
        <tbody>${visible.map(row).join("") || `<tr><td colspan="8" class="muted" style="text-align:center;padding:32px">${t("No items match.")}</td></tr>`}</tbody>
      </table></div>`;

    const refresh = () => this.render(container);
    const searchInput = container.querySelector("[data-search]");
    let timer;
    searchInput.addEventListener("input", () => {
      clearTimeout(timer);
      timer = setTimeout(() => {
        search = searchInput.value;
        refresh().then(() => {
          const input = container.querySelector("[data-search]");
          input.focus();
          input.setSelectionRange(input.value.length, input.value.length);
        });
      }, 250);
    });
    container.querySelector("[data-category]").addEventListener("change", (e) => {
      categoryId = e.target.value;
      refresh();
    });

    container.querySelector("tbody").addEventListener("click", async (event) => {
      const button = event.target.closest("[data-action]");
      if (!button) return;
      const item = items.find((i) => i.id === Number(button.closest("tr").dataset.id));
      await onAction(button.dataset.action, item, refresh, categories);
    });
    container.querySelector("tbody").addEventListener("change", async (event) => {
      const toggle = event.target.closest("[data-toggle]");
      if (!toggle) return;
      const item = items.find((i) => i.id === Number(toggle.closest("tr").dataset.id));
      const field = toggle.dataset.toggle;
      try {
        const saved = await adminApi.menu.update(item.id, toRequest({ ...item, [field]: toggle.checked }));
        Object.assign(item, saved);
        if (field === "isAvailable" && toggle.checked && !saved.isAvailable) {
          toggle.checked = false;
          toast(t("{name} has no stock. Restock it first.", { name: item.name }), { type: "error" });
          return;
        }
        const name = { name: item.name };
        toast(field === "isAvailable"
          ? (toggle.checked ? t("{name} is back on the menu", name) : t("{name} is sold out", name))
          : (toggle.checked ? t("{name} is now featured", name) : t("{name} is no longer featured", name)));
      } catch (error) {
        toggle.checked = !toggle.checked;
        throw error;
      }
    });
  },
};

function row(item, i) {
  return `
    <tr data-id="${item.id}" data-stock-row="${item.id}" style="--i:${i}">
      <td><img class="thumb" src="${escapeHtml(item.imageUrl.replace("w=800", "w=120"))}" alt="" loading="lazy"></td>
      <td data-label="${t("Item")}"><div class="cell-title">${escapeHtml(item.name)} ${item.isVegan ? `<span class="pill pill--mint">${t("Vegan")}</span>` : ""}</div>
        <div class="cell-sub" style="max-width:320px">${escapeHtml(item.description)}</div></td>
      <td data-label="${t("Category")}">${escapeHtml(item.categoryName)}</td>
      <td data-label="${t("Price")}" class="num"><strong>${formatMoney(item.price)}</strong></td>
      ${stockCell(item)}
      <td data-label="${t("Available")}"><label class="switch"><input type="checkbox" data-toggle="isAvailable" ${item.isAvailable ? "checked" : ""} aria-label="${t("{name} available", { name: escapeHtml(item.name) })}"></label></td>
      <td data-label="${t("Featured")}"><label class="switch"><input type="checkbox" data-toggle="isFeatured" ${item.isFeatured ? "checked" : ""} aria-label="${t("{name} featured", { name: escapeHtml(item.name) })}"></label></td>
      <td class="actions">
        <button class="icon-btn icon-btn--sm" type="button" data-action="restock" aria-label="Restock ${escapeHtml(item.name)}" title="${t("Restock")}"><span class="material-symbols-rounded" aria-hidden="true">inventory</span></button>
        <button class="icon-btn icon-btn--sm" type="button" data-action="edit" aria-label="Edit ${escapeHtml(item.name)}" title="${t("Edit")}"><span class="material-symbols-rounded" aria-hidden="true">edit</span></button>
        <button class="icon-btn icon-btn--sm" type="button" data-action="delete" aria-label="Delete ${escapeHtml(item.name)}" title="${t("Delete")}"><span class="material-symbols-rounded" aria-hidden="true">delete</span></button>
      </td>
    </tr>`;
}

/** The body PUT/POST /api/menuitems expects. */
// Items from the API come in the staff member's language; the English originals are in
// translations.en, and those are what must be saved (form values already hold English).
const toRequest = (i) => ({
  name: i.translations?.en?.name ?? i.name,
  description: i.translations?.en?.description ?? i.description,
  price: Number(i.price),
  imageUrl: i.imageUrl,
  calories: i.calories,
  stock: Number(i.stock ?? 0),
  isAvailable: i.isAvailable,
  isFeatured: i.isFeatured,
  isVegan: i.isVegan,
  categoryId: Number(i.categoryId),
});

async function onAction(action, item, refresh, categories) {
  if (action === "edit") return editItem(item, refresh, categories);
  if (action === "restock") return restockItem(item, refresh);
  if (action === "delete") {
    const ok = await confirmDialog({ title: `Delete ${item.name}?`, message: t("It will disappear from the menu. Items that appear in past orders can't be deleted: mark them as unavailable instead."), confirmLabel: t("Delete"), danger: true, icon: "delete" });
    if (!ok) return;
    await adminApi.menu.remove(item.id);
    toast(t("{name} deleted", { name: item.name }), { icon: "delete" });
    refresh();
  }
}

async function editItem(item, refresh, categories) {
  categories ??= await adminApi.categories.list();
  const saved = await openFormDialog({
    title: item ? t("Edit {name}", { name: item.name }) : t("New menu item"),
    icon: item ? "edit" : "add_circle",
    fields: [
      { name: "imageUrl", label: "Photo URL", type: "image", required: true, maxLength: 500, rule: "url", hint: "Paste an image link, e.g. from unsplash.com", error: "Paste a valid image URL." },
      { name: "name", label: "Name (English)", required: true, minLength: 2, maxLength: 80 },
      { name: "categoryId", label: "Category", type: "select", required: true, numeric: true, placeholder: "Choose…", translateOptions: false, options: categories.map((c) => ({ value: c.id, label: c.name })) },
      { name: "price", label: "Price", type: "number", required: true, min: 0.01, max: 999.99, step: 0.01 },
      { name: "stock", label: "Units in stock", type: "number", required: true, min: 0, max: 9999, hint: "At 0 the item shows as sold out.", default: 20 },
      { name: "calories", label: "Calories (kcal)", type: "number", min: 0, max: 5000 },
      { name: "description", label: "Description (English)", type: "textarea", maxLength: 400 },
      { name: "flags", type: "switches", options: [
        { name: "isAvailable", label: "Available", default: true },
        { name: "isFeatured", label: "Bestseller" },
        { name: "isVegan", label: "Vegan" },
      ] },
      ...translationFields(),
    ],
    values: item ? { ...item, ...translationValues(item) } : {},
    submitLabel: item ? t("Save") : t("Add to menu"),
    onSubmit: (v) => {
      const body = { ...toRequest({ ...v, description: v.description ?? "" }), translations: readTranslations(v) };
      return item ? adminApi.menu.update(item.id, body) : adminApi.menu.create(body);
    },
  });
  if (saved) {
    toast(item ? t("Item updated") : t("Item added to the menu"), { icon: "restaurant_menu" });
    refresh();
  }
}

/** The stock cell: count, colour by level, and a data-value used to skip redundant updates. */
function stockCell(item) {
  const { tone, short } = describeStock(item);
  const pill = { ok: "pill--mint", low: "pill--peach", out: "pill--error" }[tone];
  return `<td data-label="${t("Stock")}" data-stock-cell data-value="${item.stock}/${item.isAvailable}">
    <span class="pill ${pill} stock-line--bump">${item.isAvailable ? short : t("Sold out ({count})", { count: item.stock })}</span></td>`;
}

/** Sets the stock of an item. More than 0 puts it back on sale (shared with the overview). */
export async function restockItem(item, refresh) {
  const saved = await openFormDialog({
    title: t("Restock {name}", { name: item.name }),
    icon: "inventory",
    submitLabel: t("Update stock"),
    fields: [
      { name: "stock", label: "Units in stock", type: "number", required: true, min: 0, max: 9999,
        hint: "Anything above 0 puts it back on sale right away for every customer." },
    ],
    values: { stock: item.stock > 0 ? item.stock : 20 },
    onSubmit: (v) => adminApi.menu.restock(item.id, v.stock),
  });
  if (saved) {
    toast(t("{name} restocked", { name: item.name }), { icon: "inventory" });
    refresh?.();
  }
}
