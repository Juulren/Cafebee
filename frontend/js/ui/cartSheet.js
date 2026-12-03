import { cart } from "../core/cart.js";
import { ordersApi } from "../core/api.js";
import { escapeHtml, formatMoney } from "../core/format.js";
import { describeStock } from "../core/stockFeed.js";
import { createSheet } from "./sheet.js";
import { readForm, showErrors, validateLocally, withLoading, clearErrors } from "./forms.js";
import { toast } from "./toast.js";
import { t } from "../i18n/i18n.js";

export const LAST_ORDER_KEY = "cafebee.lastOrder";

let sheet;

/**
 * The order panel: review cart → checkout form → confirmation with tracking code.
 * Places the order through POST /api/orders.
 */
export function initCartSheet() {
  sheet = createSheet({
    title: `<span class="material-symbols-rounded" aria-hidden="true">shopping_bag</span>${t("Your order")}`,
    label: t("Your order"),
    body: `
      <div class="checkout-step" data-step="cart"><div data-cart-lines></div></div>

      <form class="checkout-step" data-step="checkout" novalidate hidden>
        <p class="muted">${t("We'll call your name when it's ready. Pay at the counter.")}</p>
        <div class="form-grid">
          <div class="field">
            <input class="field__input" id="co-name" name="customerName" placeholder=" " required minlength="2" maxlength="80" data-rule="name" autocomplete="name" data-error="Tell us your name.">
            <label class="field__label" for="co-name">${t("Your name")}</label>
            <span class="field__error"></span>
          </div>
          <div class="field">
            <input class="field__input" id="co-phone" name="customerPhone" type="tel" placeholder=" " required maxlength="30" data-rule="phone" inputmode="tel" autocomplete="tel" data-error="We need a phone number in case something changes.">
            <label class="field__label" for="co-phone">${t("Phone")}</label>
            <span class="field__error"></span>
          </div>
          <div class="segmented" role="radiogroup" aria-label="${t("Order type")}">
            <label><input type="radio" name="type" value="TakeAway" checked><span><span class="material-symbols-rounded" aria-hidden="true">takeout_dining</span>${t("Take away")}</span></label>
            <label><input type="radio" name="type" value="DineIn"><span><span class="material-symbols-rounded" aria-hidden="true">table_restaurant</span>${t("Dine in")}</span></label>
          </div>
          <div class="field" data-table-field hidden>
            <input class="field__input" id="co-table" name="tableNumber" type="number" min="1" max="50" step="1" inputmode="numeric" placeholder=" " data-error="Enter a table number from 1 to 50.">
            <label class="field__label" for="co-table">${t("Table number")}</label>
            <span class="field__hint">${t("It's on the little bee sign on your table.")}</span>
            <span class="field__error"></span>
          </div>
          <div class="field">
            <textarea class="field__input" id="co-notes" name="notes" placeholder=" " maxlength="300"></textarea>
            <label class="field__label" for="co-notes">${t("Notes (oat milk, no sugar…)")}</label>
            <span class="field__error"></span>
          </div>
          <div class="form-alert" hidden><span class="material-symbols-rounded" aria-hidden="true">error</span><span></span></div>
        </div>
      </form>

      <div class="checkout-step" data-step="done" hidden></div>`,
    footer: `<div data-cart-footer></div>`,
    onToggle: (isOpen) => {
      document.body.dataset.cartOpen = String(isOpen);
      document.dispatchEvent(new Event("cart:toggle"));
      if (!isOpen && currentStep === "done") showStep("cart");
    },
  });

  const form = sheet.element.querySelector("form");
  form.addEventListener("change", (event) => {
    if (event.target.name === "type") {
      const dineIn = event.target.value === "DineIn";
      const tableField = form.querySelector("[data-table-field]");
      tableField.hidden = !dineIn;
      form.elements.tableNumber.required = dineIn;
    }
  });
  form.addEventListener("submit", (event) => {
    event.preventDefault();
    placeOrder();
  });

  sheet.body.addEventListener("click", onLineAction);
  sheet.footer.addEventListener("click", onFooterAction);

  cart.addEventListener("change", render);
  render();
}

export function openCart(trigger) {
  if (currentStep === "done") showStep("cart");
  sheet.open(trigger);
}

let currentStep = "cart";

function showStep(step) {
  currentStep = step;
  sheet.element.querySelectorAll("[data-step]").forEach((el) => (el.hidden = el.dataset.step !== step));
  render();
}

function render() {
  if (currentStep !== "done") renderLines();
  renderFooter();
}

function renderLines() {
  const host = sheet.body.querySelector("[data-cart-lines]");
  if (cart.isEmpty) {
    host.innerHTML = `
      <div class="empty-state">
        <span class="material-symbols-rounded" aria-hidden="true">local_cafe</span>
        <h3>${t("Your order is empty")}</h3>
        <p>${t("Pick something from the menu. We'll have it ready in minutes.")}</p>
        <a class="btn btn--honey" href="menu.html">${t("Browse the menu")}</a>
      </div>`;
    if (currentStep === "checkout") showStep("cart");
    return;
  }

  host.innerHTML = cart.lines
    .map(
      (line) => `
      <div class="cart-line${lineProblem(line) ? " has-problem" : ""}" data-id="${line.id}">
        <img src="${escapeHtml(line.imageUrl)}" alt="" loading="lazy">
        <div>
          <p class="cart-line__name">${escapeHtml(line.name)}</p>
          <span class="cart-line__price">${t("{price} each", { price: formatMoney(line.price) })}</span>
          ${lineProblem(line) ? `<span class="cart-line__warning">${lineProblem(line)}</span>` : lineNote(line)}
        </div>
        <div class="cart-line__side">
          <strong>${formatMoney(line.price * line.quantity)}</strong>
          <div class="qty">
            <button class="icon-btn icon-btn--sm" type="button" data-action="dec" aria-label="${t("One less {name}", { name: escapeHtml(line.name) })}">
              <span class="material-symbols-rounded" aria-hidden="true">${line.quantity === 1 ? "delete" : "remove"}</span>
            </button>
            <span class="qty__value" aria-live="polite">${line.quantity}</span>
            <button class="icon-btn icon-btn--sm" type="button" data-action="inc" aria-label="${t("One more {name}", { name: escapeHtml(line.name) })}" ${line.stock != null && line.quantity >= line.stock ? "disabled" : ""}>
              <span class="material-symbols-rounded" aria-hidden="true">add</span>
            </button>
          </div>
        </div>
      </div>`,
    )
    .join("");
}

function renderFooter() {
  const footer = sheet.footer.querySelector("[data-cart-footer]");
  sheet.footer.hidden = cart.isEmpty && currentStep !== "done";

  const blocked = cart.problems.length > 0;
  if (currentStep === "cart" && !cart.isEmpty) {
    footer.innerHTML = `
      <div class="cart-total"><span>${t("Total")}</span><span class="price">${formatMoney(cart.total)}</span></div>
      ${blocked ? `<p class="cart-blocked"><span class="material-symbols-rounded" aria-hidden="true">info</span>${t("Remove or lower the marked items to continue.")}</p>` : ""}
      <button class="btn btn--primary btn--lg btn--block" type="button" data-action="checkout" ${blocked ? "disabled" : ""}>
        <span>${t("Checkout")}</span><span class="material-symbols-rounded" aria-hidden="true">arrow_forward</span>
      </button>`;
  } else if (currentStep === "checkout") {
    footer.innerHTML = `
      <div class="cart-total"><span>${cart.count === 1 ? t("1 item") : t("{count} items", { count: cart.count })}</span><span class="price">${formatMoney(cart.total)}</span></div>
      <div style="display:flex;gap:var(--space-2)">
        <button class="btn btn--outlined" type="button" data-action="back"><span class="material-symbols-rounded" aria-hidden="true">arrow_back</span><span>${t("Back")}</span></button>
        <button class="btn btn--primary btn--block" type="button" data-action="place" ${blocked ? "disabled" : ""}><span>${t("Place order")}</span></button>
      </div>`;
  } else if (currentStep === "done") {
    footer.innerHTML = `<button class="btn btn--tonal btn--block" type="button" data-close>${t("Keep browsing")}</button>`;
  } else {
    footer.innerHTML = "";
  }
}

function onLineAction(event) {
  const button = event.target.closest("[data-action]");
  const line = event.target.closest(".cart-line");
  if (!button || !line) return;
  const id = Number(line.dataset.id);
  const current = cart.lines.find((l) => l.id === id);
  if (button.dataset.action === "inc") cart.setQuantity(id, current.quantity + 1);
  if (button.dataset.action === "dec") {
    if (current.quantity === 1) {
      cart.remove(id);
      toast(t("{name} removed", { name: current.name }), {
        icon: "delete",
        action: { label: t("Undo"), onClick: () => cart.add(current, current.quantity) },
      });
    } else {
      cart.setQuantity(id, current.quantity - 1);
    }
  }
}

function onFooterAction(event) {
  const action = event.target.closest("[data-action]")?.dataset.action;
  if (action === "checkout") {
    showStep("checkout");
    sheet.element.querySelector("#co-name").focus();
  }
  if (action === "back") showStep("cart");
  if (action === "place") placeOrder();
}

async function placeOrder() {
  const form = sheet.element.querySelector("form");
  if (!validateLocally(form)) return;

  const data = readForm(form);
  const button = sheet.footer.querySelector('[data-action="place"]');

  await withLoading(button, async () => {
    try {
      const order = await ordersApi.place({
        customerName: data.customerName,
        customerPhone: data.customerPhone,
        type: data.type,
        tableNumber: data.type === "DineIn" ? data.tableNumber : null,
        notes: data.notes || null,
        items: cart.toOrderItems(),
      });
      localStorage.setItem(LAST_ORDER_KEY, order.trackingCode);
      cart.clear();
      form.reset();
      clearErrors(form);
      form.querySelector("[data-table-field]").hidden = true;
      showDone(order);
    } catch (error) {
      showErrors(form, error);
    }
  });
}

function showDone(order) {
  const done = sheet.element.querySelector('[data-step="done"]');
  done.innerHTML = `
    <div class="success-box">
      <span class="check material-symbols-rounded" aria-hidden="true">check</span>
      <h3 style="margin:0">${t("Thanks, {name}!", { name: escapeHtml(order.customerName.split(" ")[0]) })}</h3>
      <p class="muted" style="margin:0">${t("Your order is in. Show this code at the counter or use it to follow your order.")}</p>
      <span class="code">${escapeHtml(order.trackingCode)}</span>
      <p style="margin:0"><strong>${formatMoney(order.total)}</strong> · ${order.type === "DineIn" ? t("Table {number}", { number: order.tableNumber }) : t("Take away")}</p>
      <a class="btn btn--honey" href="track.html?code=${encodeURIComponent(order.trackingCode)}">
        <span class="material-symbols-rounded" aria-hidden="true">receipt_long</span><span>${t("Track my order")}</span>
      </a>
    </div>`;
  showStep("done");
}

/** Why a line can't be ordered as it is, or "" when it's fine. */
function lineProblem(line) {
  if (line.isAvailable === false) return t("Sold out. Please remove it.");
  if (line.stock != null && line.quantity > line.stock) return t("Only {count} left. Please lower the quantity.", { count: line.stock });
  return "";
}

/** A friendly heads-up when few are left (not a problem). */
function lineNote(line) {
  if (line.stock == null || line.stock > 5) return "";
  const { tone, text } = describeStock(line);
  return `<span class="stock-line stock-line--${tone}" style="margin-top:2px"><span class="stock-dot" aria-hidden="true"></span><span>${text}</span></span>`;
}
