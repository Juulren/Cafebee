import { escapeHtml, formatMoney } from "../core/format.js";
import { openDialog, closeDialog } from "./dialog.js";
import { addToCart } from "./menuCard.js";

let dialog;
let current;
let quantity = 1;

/** Large view of a menu item with a quantity picker. */
export function openItemDialog(item) {
  dialog ??= createDialog();
  current = item;
  quantity = 1;

  dialog.querySelector("[data-media]").innerHTML =
    `<img src="${escapeHtml(item.imageUrl.replace("w=800", "w=1200"))}" alt="${escapeHtml(item.name)}">`;
  dialog.querySelector("[data-meta]").innerHTML = [
    `<span class="pill pill--lavender">${escapeHtml(item.categoryName)}</span>`,
    item.isFeatured ? `<span class="pill pill--honey"><span class="material-symbols-rounded icon-filled" aria-hidden="true">star</span>Bestseller</span>` : "",
    item.isVegan ? `<span class="pill pill--mint"><span class="material-symbols-rounded" aria-hidden="true">eco</span>Vegan</span>` : "",
    item.calories != null ? `<span class="pill pill--sky"><span class="material-symbols-rounded" aria-hidden="true">local_fire_department</span>${item.calories} kcal</span>` : "",
    item.isAvailable ? "" : `<span class="pill pill--error">Sold out today</span>`,
  ].join("");
  dialog.querySelector("[data-title]").textContent = item.name;
  dialog.querySelector("[data-desc]").textContent = item.description;
  dialog.querySelector("[data-price]").textContent = formatMoney(item.price);
  dialog.querySelector("[data-qty-row]").hidden = !item.isAvailable;
  update();
  openDialog(dialog);
}

function createDialog() {
  const el = document.createElement("dialog");
  el.className = "dialog";
  el.setAttribute("aria-labelledby", "item-dialog-title");
  el.innerHTML = `
    <button class="icon-btn dialog__close" type="button" data-close-dialog aria-label="Close">
      <span class="material-symbols-rounded" aria-hidden="true">close</span>
    </button>
    <div class="item-dialog__media" data-media></div>
    <div class="dialog__body" style="padding-top:var(--space-5)">
      <div class="item-dialog__meta" data-meta></div>
      <h2 id="item-dialog-title" data-title style="font-size:var(--fs-2xl);margin-bottom:var(--space-2)"></h2>
      <p class="muted" data-desc></p>
      <span class="price" data-price></span>
    </div>
    <div class="dialog__actions" style="justify-content:space-between;align-items:center">
      <div class="qty" data-qty-row>
        <button class="icon-btn icon-btn--sm" type="button" data-qty="-1" aria-label="One less"><span class="material-symbols-rounded" aria-hidden="true">remove</span></button>
        <span class="qty__value" data-qty-value aria-live="polite">1</span>
        <button class="icon-btn icon-btn--sm" type="button" data-qty="1" aria-label="One more"><span class="material-symbols-rounded" aria-hidden="true">add</span></button>
      </div>
      <button class="btn btn--primary" type="button" data-add style="flex:1;max-width:280px"></button>
    </div>`;
  document.body.append(el);

  el.addEventListener("click", (event) => {
    const step = event.target.closest("[data-qty]");
    if (step) {
      quantity = Math.min(20, Math.max(1, quantity + Number(step.dataset.qty)));
      update();
    }
    if (event.target.closest("[data-add]") && current.isAvailable) {
      const image = el.querySelector("[data-media] img");
      closeDialog(el);
      addToCart(current, quantity, image);
    }
  });
  return el;
}

function update() {
  dialog.querySelector("[data-qty-value]").textContent = quantity;
  const add = dialog.querySelector("[data-add]");
  add.disabled = !current.isAvailable;
  add.innerHTML = current.isAvailable
    ? `<span class="material-symbols-rounded" aria-hidden="true">add_shopping_cart</span><span>Add · ${formatMoney(current.price * quantity)}</span>`
    : `<span>Sold out today</span>`;
}
