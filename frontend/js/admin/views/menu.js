import { adminApi } from "../session.js";
import { escapeHtml, formatMoney } from "../../core/format.js";
import { openFormDialog } from "../formDialog.js";
import { confirmDialog } from "../../ui/dialog.js";
import { toast } from "../../ui/toast.js";

let search = "";
let categoryId = "";

export const menuView = {
  id: "menu",
  label: "Menu",
  icon: "restaurant_menu",
  primaryAction: { label: "New item", icon: "add", run: (refresh) => editItem(null, refresh) },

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
          <span class="visually-hidden">Search items</span>
          <input type="search" placeholder="Search items" value="${escapeHtml(search)}" data-search>
        </label>
        <select class="field__input" data-category style="min-height:48px;padding-top:0;padding-bottom:0;max-width:240px;border-radius:var(--r-full)" aria-label="Filter by category">
          <option value="">All categories</option>
          ${categories.map((c) => `<option value="${c.id}" ${String(c.id) === categoryId ? "selected" : ""}>${escapeHtml(c.name)} (${c.itemCount})</option>`).join("")}
        </select>
      </div>
      <div class="table-wrap"><table class="data-table">
        <thead><tr><th></th><th>Item</th><th>Category</th><th class="num">Price</th><th>Available</th><th>Featured</th><th class="actions">Actions</th></tr></thead>
        <tbody>${visible.map(row).join("") || `<tr><td colspan="7" class="muted" style="text-align:center;padding:32px">No items match.</td></tr>`}</tbody>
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
        await adminApi.menu.update(item.id, toRequest({ ...item, [field]: toggle.checked }));
        item[field] = toggle.checked;
        toast(field === "isAvailable" ? `${item.name} is ${toggle.checked ? "back on the menu" : "sold out"}` : `${item.name} ${toggle.checked ? "is now featured" : "is no longer featured"}`);
      } catch (error) {
        toggle.checked = !toggle.checked;
        throw error;
      }
    });
  },
};

function row(item, i) {
  return `
    <tr data-id="${item.id}" style="--i:${i}">
      <td><img class="thumb" src="${escapeHtml(item.imageUrl.replace("w=800", "w=120"))}" alt="" loading="lazy"></td>
      <td data-label="Item"><div class="cell-title">${escapeHtml(item.name)} ${item.isVegan ? `<span class="pill pill--mint">Vegan</span>` : ""}</div>
        <div class="cell-sub" style="max-width:320px">${escapeHtml(item.description)}</div></td>
      <td data-label="Category">${escapeHtml(item.categoryName)}</td>
      <td data-label="Price" class="num"><strong>${formatMoney(item.price)}</strong></td>
      <td data-label="Available"><label class="switch"><input type="checkbox" data-toggle="isAvailable" ${item.isAvailable ? "checked" : ""} aria-label="${escapeHtml(item.name)} available"></label></td>
      <td data-label="Featured"><label class="switch"><input type="checkbox" data-toggle="isFeatured" ${item.isFeatured ? "checked" : ""} aria-label="${escapeHtml(item.name)} featured"></label></td>
      <td class="actions">
        <button class="icon-btn icon-btn--sm" type="button" data-action="edit" aria-label="Edit ${escapeHtml(item.name)}" title="Edit"><span class="material-symbols-rounded" aria-hidden="true">edit</span></button>
        <button class="icon-btn icon-btn--sm" type="button" data-action="delete" aria-label="Delete ${escapeHtml(item.name)}" title="Delete"><span class="material-symbols-rounded" aria-hidden="true">delete</span></button>
      </td>
    </tr>`;
}

/** The body PUT/POST /api/menuitems expects. */
const toRequest = (i) => ({
  name: i.name,
  description: i.description,
  price: Number(i.price),
  imageUrl: i.imageUrl,
  calories: i.calories,
  isAvailable: i.isAvailable,
  isFeatured: i.isFeatured,
  isVegan: i.isVegan,
  categoryId: Number(i.categoryId),
});

async function onAction(action, item, refresh, categories) {
  if (action === "edit") return editItem(item, refresh, categories);
  if (action === "delete") {
    const ok = await confirmDialog({ title: `Delete ${item.name}?`, message: "It will disappear from the menu. Items that appear in past orders can't be deleted: mark them as unavailable instead.", confirmLabel: "Delete", danger: true, icon: "delete" });
    if (!ok) return;
    await adminApi.menu.remove(item.id);
    toast(`${item.name} deleted`, { icon: "delete" });
    refresh();
  }
}

async function editItem(item, refresh, categories) {
  categories ??= await adminApi.categories.list();
  const saved = await openFormDialog({
    title: item ? `Edit ${item.name}` : "New menu item",
    icon: item ? "edit" : "add_circle",
    fields: [
      { name: "imageUrl", label: "Photo URL", type: "image", required: true, maxLength: 500, hint: "Paste an image link, e.g. from unsplash.com", error: "Paste a valid image URL." },
      { name: "name", label: "Name", required: true, minLength: 2, maxLength: 80 },
      { name: "categoryId", label: "Category", type: "select", required: true, numeric: true, placeholder: "Choose…", options: categories.map((c) => ({ value: c.id, label: c.name })) },
      { name: "price", label: "Price", type: "number", required: true, min: 0.01, max: 999.99, step: 0.01 },
      { name: "calories", label: "Calories (kcal)", type: "number", min: 0, max: 5000 },
      { name: "description", label: "Description", type: "textarea", maxLength: 400 },
      { name: "flags", type: "switches", options: [
        { name: "isAvailable", label: "Available", default: true },
        { name: "isFeatured", label: "Bestseller" },
        { name: "isVegan", label: "Vegan" },
      ] },
    ],
    values: item ?? {},
    submitLabel: item ? "Save" : "Add to menu",
    onSubmit: (v) => {
      const body = toRequest({ ...v, description: v.description ?? "" });
      return item ? adminApi.menu.update(item.id, body) : adminApi.menu.create(body);
    },
  });
  if (saved) {
    toast(item ? "Item updated" : "Item added to the menu", { icon: "restaurant_menu" });
    refresh();
  }
}
