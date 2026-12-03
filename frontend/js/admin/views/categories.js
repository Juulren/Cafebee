import { adminApi } from "../session.js";
import { escapeHtml } from "../../core/format.js";
import { openFormDialog } from "../formDialog.js";
import { confirmDialog } from "../../ui/dialog.js";
import { toast } from "../../ui/toast.js";

const FIELDS = [
  { name: "name", label: "Name", required: true, minLength: 2, maxLength: 60 },
  { name: "icon", label: "Icon", maxLength: 50, hint: "A Material Symbols name, e.g. coffee, cake, eco" },
  { name: "sortOrder", label: "Position", type: "number", min: 0, max: 999, hint: "Lower numbers show first" },
  { name: "description", label: "Description", type: "textarea", maxLength: 250 },
];

export const categoriesView = {
  id: "categories",
  label: "Categories",
  icon: "category",
  primaryAction: { label: "New category", icon: "add", run: (refresh) => editCategory(null, refresh) },

  async render(container) {
    const categories = await adminApi.categories.list();
    container.innerHTML = `
      <div class="table-wrap"><table class="data-table">
        <thead><tr><th></th><th>Category</th><th class="num">Position</th><th class="num">Items</th><th class="actions">Actions</th></tr></thead>
        <tbody>${categories
          .map(
            (c, i) => `
          <tr data-id="${c.id}" style="--i:${i}">
            <td><span class="material-symbols-rounded" style="display:grid;place-items:center;width:44px;height:44px;border-radius:12px;background:var(--c-honey-soft);color:var(--c-on-honey)" aria-hidden="true">${escapeHtml(c.icon)}</span></td>
            <td data-label="Category"><div class="cell-title">${escapeHtml(c.name)}</div><div class="cell-sub">${escapeHtml(c.description)}</div></td>
            <td data-label="Position" class="num">${c.sortOrder}</td>
            <td data-label="Items" class="num">${c.itemCount}</td>
            <td class="actions">
              <button class="icon-btn icon-btn--sm" type="button" data-action="edit" aria-label="Edit ${escapeHtml(c.name)}" title="Edit"><span class="material-symbols-rounded" aria-hidden="true">edit</span></button>
              <button class="icon-btn icon-btn--sm" type="button" data-action="delete" aria-label="Delete ${escapeHtml(c.name)}" title="Delete"><span class="material-symbols-rounded" aria-hidden="true">delete</span></button>
            </td>
          </tr>`,
          )
          .join("")}</tbody>
      </table></div>`;

    const refresh = () => this.render(container);
    container.querySelector("tbody").addEventListener("click", async (event) => {
      const button = event.target.closest("[data-action]");
      if (!button) return;
      const category = categories.find((c) => c.id === Number(button.closest("tr").dataset.id));
      if (button.dataset.action === "edit") return editCategory(category, refresh);

      const ok = await confirmDialog({
        title: `Delete ${category.name}?`,
        message: category.itemCount ? `It still has ${category.itemCount} items. Move or delete them first.` : "This can't be undone.",
        confirmLabel: "Delete",
        danger: true,
        icon: "delete",
      });
      if (!ok) return;
      await adminApi.categories.remove(category.id);
      toast(`${category.name} deleted`, { icon: "delete" });
      refresh();
    });
  },
};

async function editCategory(category, refresh) {
  const saved = await openFormDialog({
    title: category ? `Edit ${category.name}` : "New category",
    icon: "category",
    fields: FIELDS,
    values: category ?? { icon: "restaurant", sortOrder: 10 },
    onSubmit: (v) => {
      const body = { ...v, description: v.description ?? "", icon: v.icon ?? "restaurant", sortOrder: v.sortOrder ?? 0 };
      return category ? adminApi.categories.update(category.id, body) : adminApi.categories.create(body);
    },
  });
  if (saved) {
    toast(category ? "Category updated" : "Category created", { icon: "category" });
    refresh();
  }
}
