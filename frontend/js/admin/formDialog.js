import { escapeHtml } from "../core/format.js";
import { openDialog, closeDialog } from "../ui/dialog.js";
import { showErrors, validateLocally, withLoading } from "../ui/forms.js";
import { t } from "../i18n/i18n.js";

/**
 * Builds a create/edit dialog from a list of fields, so every resource reuses the same form code.
 *
 * openFormDialog({
 *   title: "New category",
 *   fields: [{ name: "name", label: "Name", required: true }, ...],
 *   values: { name: "Coffee" },
 *   onSubmit: async (values) => api.create(values),   // throw to show API errors in the form
 * }) -> Promise<boolean>  (true when saved)
 */
export function openFormDialog({ title, icon = "edit", fields, values = {}, submitLabel = t("Save"), onSubmit }) {
  return new Promise((resolve) => {
    const dialog = document.createElement("dialog");
    dialog.className = "dialog form-dialog";
    dialog.style.width = "min(100% - 32px, 640px)";
    dialog.innerHTML = `
      <form novalidate>
        <div class="dialog__header">
          <h2 style="display:flex;align-items:center;gap:8px;font-size:var(--fs-xl);margin:0">
            <span class="material-symbols-rounded" aria-hidden="true">${icon}</span>${escapeHtml(title)}</h2>
          <button class="icon-btn" type="button" data-close-dialog aria-label="${t("Close")}"><span class="material-symbols-rounded" aria-hidden="true">close</span></button>
        </div>
        <div class="dialog__body">
          ${renderFields(fields, values)}
          <div class="form-alert" hidden><span class="material-symbols-rounded" aria-hidden="true">error</span><span></span></div>
        </div>
        <div class="dialog__actions">
          <button class="btn btn--text" type="button" data-close-dialog>${t("Cancel")}</button>
          <button class="btn btn--primary" type="submit"><span>${escapeHtml(submitLabel)}</span></button>
        </div>
      </form>`;
    document.body.append(dialog);

    const form = dialog.querySelector("form");
    let saved = false;

    wireImagePreview(form);
    wireConditions(form, fields);

    form.addEventListener("submit", (event) => {
      event.preventDefault();
      if (!validateLocally(form)) return;
      withLoading(form.querySelector("[type=submit]"), async () => {
        try {
          await onSubmit(readValues(form, fields));
          saved = true;
          closeDialog(dialog);
        } catch (error) {
          showErrors(form, error);
        }
      });
    });

    dialog.addEventListener("close", () => {
      dialog.remove();
      resolve(saved);
    });

    openDialog(dialog);
    form.querySelector("input, select, textarea")?.focus();
  });
}

function renderFields(fields, values) {
  const groups = [];
  let row = [];
  for (const field of fields) {
    // Short fields sit side by side; "full" fields take a whole row.
    if (field.full || ["textarea", "switches"].includes(field.type)) {
      if (row.length) groups.push(row);
      groups.push([field]);
      row = [];
    } else {
      row.push(field);
      if (row.length === 2) {
        groups.push(row);
        row = [];
      }
    }
  }
  if (row.length) groups.push(row);

  return groups
    .map((group) =>
      group.length > 1
        ? `<div class="form-grid form-grid--2">${group.map((f) => renderField(f, values)).join("")}</div>`
        : renderField(group[0], values),
    )
    .join("");
}

function renderField(field, values) {
  const id = `f-${field.name}`;
  const value = values[field.name] ?? field.default ?? "";
  const attrs = [
    `id="${id}"`,
    `name="${field.name}"`,
    field.required ? "required" : "",
    field.min !== undefined ? `min="${field.min}"` : "",
    field.max !== undefined ? `max="${field.max}"` : "",
    // Number fields take whole numbers unless a step like 0.01 says otherwise.
    field.step !== undefined ? `step="${field.step}"` : field.type === "number" ? 'step="1"' : "",
    field.rule ? `data-rule="${field.rule}"` : "",
    field.inputmode ? `inputmode="${field.inputmode}"` : field.type === "number" ? `inputmode="${String(field.step ?? 1).includes(".") ? "decimal" : "numeric"}"` : "",
    field.maxLength ? `maxlength="${field.maxLength}"` : "",
    field.minLength ? `minlength="${field.minLength}"` : "",
    field.error ? `data-error="${escapeHtml(field.raw ? field.error : t(field.error))}"` : "",
  ].join(" ");
  const hint = field.hint ? `<span class="field__hint">${escapeHtml(field.raw ? field.hint : t(field.hint))}</span>` : "";
  const label = `<label class="field__label" for="${id}">${escapeHtml(field.raw ? field.label : t(field.label))}</label>`;
  const wrap = (input) =>
    `<div class="field" data-field="${field.name}">${input}${label}${hint}<span class="field__error"></span></div>`;

  switch (field.type) {
    case "textarea":
      return wrap(`<textarea class="field__input" placeholder=" " ${attrs}>${escapeHtml(value)}</textarea>`);
    case "select":
      return wrap(`<select class="field__input" ${attrs}>
        ${field.placeholder ? `<option value="">${escapeHtml(t(field.placeholder))}</option>` : ""}
        ${field.options.map((o) => `<option value="${escapeHtml(o.value)}" ${String(o.value) === String(value) ? "selected" : ""}>${escapeHtml(field.translateOptions === false ? o.label : t(o.label))}</option>`).join("")}
      </select>`);
    case "switches":
      return `<div class="toggle-row">${field.options
        .map(
          (o) => `<label class="switch"><input type="checkbox" name="${o.name}" ${values[o.name] ?? o.default ? "checked" : ""}> ${escapeHtml(t(o.label))}</label>`,
        )
        .join("")}</div>`;
    case "image":
      return `<div class="image-preview" data-preview-for="${field.name}">${value ? `<img src="${escapeHtml(value)}" alt="">` : ""}</div>` +
        wrap(`<input class="field__input" type="url" placeholder=" " value="${escapeHtml(value)}" ${attrs}>`);
    default:
      return wrap(`<input class="field__input" type="${field.type ?? "text"}" placeholder=" " value="${escapeHtml(value)}" ${attrs}>`);
  }
}

function readValues(form, fields) {
  const values = {};
  for (const field of fields) {
    if (field.type === "switches") {
      for (const o of field.options) values[o.name] = form.elements[o.name].checked;
      continue;
    }
    const el = form.elements[field.name];
    if (el.closest(".field")?.hidden) {
      values[field.name] = null;
      continue;
    }
    const raw = el.value.trim();
    if (field.type === "number" || field.numeric) values[field.name] = raw === "" ? null : Number(raw);
    else values[field.name] = raw === "" && !field.required ? null : raw;
  }
  return values;
}

function wireImagePreview(form) {
  form.querySelectorAll("[data-preview-for]").forEach((preview) => {
    const input = form.elements[preview.dataset.previewFor];
    input.addEventListener("change", () => {
      preview.innerHTML = input.value ? `<img src="${escapeHtml(input.value)}" alt="">` : "";
    });
  });
}

/** Fields with showWhen: { field, equals } only appear when another field has that value. */
function wireConditions(form, fields) {
  const conditional = fields.filter((f) => f.showWhen);
  if (!conditional.length) return;
  const update = () => {
    for (const f of conditional) {
      const visible = form.elements[f.showWhen.field].value === f.showWhen.equals;
      const wrapper = form.querySelector(`[data-field="${f.name}"]`);
      wrapper.hidden = !visible;
      form.elements[f.name].required = visible && !!f.required;
    }
  };
  form.addEventListener("change", update);
  update();
}
