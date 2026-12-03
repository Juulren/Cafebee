import { escapeHtml, formatMoney } from "../core/format.js";
import { describeStock } from "../core/stockFeed.js";
import { cart } from "../core/cart.js";
import { openDialog, closeDialog } from "./dialog.js";
import { addToCart } from "./menuCard.js";
import { t } from "../i18n/i18n.js";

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
    item.isFeatured ? `<span class="pill pill--honey"><span class="material-symbols-rounded icon-filled" aria-hidden="true">star</span>${t("Bestseller")}</span>` : "",
    item.isVegan ? `<span class="pill pill--mint"><span class="material-symbols-rounded" aria-hidden="true">eco</span>${t("Vegan")}</span>` : "",
    item.calories != null ? `<span class="pill pill--sky"><span class="material-symbols-rounded" aria-hidden="true">local_fire_department</span>${t("{count} kcal", { count: item.calories })}</span>` : "",
    item.isAvailable ? "" : `<span class="pill pill--error">${t("Sold out today")}</span>`,
  ].join("");
  dialog.querySelector("[data-title]").textContent = item.name;
  dialog.querySelector("[data-desc]").textContent = item.description;
  dialog.querySelector("[data-price]").textContent = formatMoney(item.price);
  update();
  openDialog(dialog);
}

/** Called when live stock changes: updates the dialog if it shows this item. */
export function refreshItemDialog(item) {
  if (!dialog?.open || current?.id !== item.id) return;
  current = item;
  update();
}

function createDialog() {
  const el = document.createElement("dialog");
  el.className = "dialog";
  el.setAttribute("aria-labelledby", "item-dialog-title");
  el.innerHTML = `
    <button class="icon-btn dialog__close" type="button" data-close-dialog aria-label="${t("Close")}">
      <span class="material-symbols-rounded" aria-hidden="true">close</span>
    </button>
    <div class="item-dialog__media" data-media></div>
    <div class="dialog__body" style="padding-top:var(--space-5)">
      <div class="item-dialog__meta" data-meta></div>
      <h2 id="item-dialog-title" data-title style="font-size:var(--fs-2xl);margin-bottom:var(--space-2)"></h2>
      <p class="muted" data-desc></p>
      <div style="display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap">
        <span class="price" data-price></span>
        <p class="stock-line" data-dialog-stock></p>
      </div>
    </div>
    <div class="dialog__actions" style="justify-content:space-between;align-items:center">
      <div class="qty" data-qty-row>
        <button class="icon-btn icon-btn--sm" type="button" data-qty="-1" aria-label="${t("One less")}"><span class="material-symbols-rounded" aria-hidden="true">remove</span></button>
        <span class="qty__value" data-qty-value aria-live="polite">1</span>
        <button class="icon-btn icon-btn--sm" type="button" data-qty="1" aria-label="${t("One more")}"><span class="material-symbols-rounded" aria-hidden="true">add</span></button>
      </div>
      <button class="btn btn--primary" type="button" data-add style="flex:1;max-width:280px"></button>
    </div>`;
  document.body.append(el);

  el.addEventListener("click", (event) => {
    const step = event.target.closest("[data-qty]");
    if (step) {
      quantity = Math.min(maxQuantity(), Math.max(1, quantity + Number(step.dataset.qty)));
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

/** No more than what's left, minus what's already in the cart. */
const maxQuantity = () => Math.max(1, Math.min(20, cart.roomFor(current)));

function update() {
  const room = cart.roomFor(current);
  const canAdd = current.isAvailable && room > 0;
  quantity = Math.min(quantity, Math.max(1, room));
  dialog.querySelector("[data-qty-value]").textContent = quantity;
  dialog.querySelector("[data-qty-row]").hidden = !canAdd;

  const stock = describeStock(current);
  const stockEl = dialog.querySelector("[data-dialog-stock]");
  stockEl.className = `stock-line stock-line--${stock.tone} stock-line--bump`;
  stockEl.innerHTML = `<span class="stock-dot" aria-hidden="true"></span><span>${stock.text}</span>`;

  const add = dialog.querySelector("[data-add]");
  add.disabled = !canAdd;
  if (current.isAvailable && room <= 0) {
    add.innerHTML = `<span>${t("All {count} left are in your order", { count: current.stock })}</span>`;
    return;
  }
  add.innerHTML = current.isAvailable
    ? `<span class="material-symbols-rounded" aria-hidden="true">add_shopping_cart</span><span>${t("Add · {total}", { total: formatMoney(current.price * quantity) })}</span>`
    : `<span>${t("Sold out today")}</span>`;
}
