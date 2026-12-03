import { ordersApi } from "../core/api.js";
import { escapeHtml, formatDateTime, formatMoney } from "../core/format.js";
import { initLayout } from "../ui/layout.js";
import { LAST_ORDER_KEY } from "../ui/cartSheet.js";
import { showErrors, validateLocally, withLoading } from "../ui/forms.js";
import { t } from "../i18n/i18n.js";

initLayout({ page: "track" });

const form = document.querySelector("[data-track-form]");
const result = document.querySelector("[data-track-result]");
const REFRESH_MS = 15000;
let timer;

const STEPS = [
  { status: "Pending", label: t("Received"), icon: "receipt_long" },
  { status: "Preparing", label: t("Preparing"), icon: "coffee_maker" },
  { status: "Ready", label: t("Ready"), icon: "notifications_active" },
  { status: "Completed", label: t("Picked up"), icon: "done_all" },
];

const MESSAGES = {
  Pending: t("We've got your order. A barista will start on it in a moment."),
  Preparing: t("Your order is being made right now."),
  Ready: t("Your order is ready! Come to the counter and say your name."),
  Completed: t("Enjoy! Thanks for visiting Cafebee."),
  Cancelled: t("This order was cancelled. Ask at the counter if you think this is a mistake."),
};

// Prefill from ?code=… or from the last order placed on this device.
const initial = new URLSearchParams(location.search).get("code") ?? localStorage.getItem(LAST_ORDER_KEY);
if (initial) {
  form.elements.code.value = initial;
  track(initial);
}

form.addEventListener("submit", (event) => {
  event.preventDefault();
  if (!validateLocally(form)) return;
  withLoading(form.querySelector("[type=submit]"), () => track(form.elements.code.value));
});

async function track(rawCode, { quiet = false } = {}) {
  const code = rawCode.trim().toUpperCase();
  clearTimeout(timer);
  try {
    const order = await ordersApi.track(code);
    history.replaceState(null, "", `?code=${encodeURIComponent(code)}`);
    render(order, quiet);
    if (!["Completed", "Cancelled"].includes(order.status)) {
      timer = setTimeout(() => track(code, { quiet: true }), REFRESH_MS);
    }
  } catch (error) {
    result.innerHTML = "";
    if (error.status === 404) error.message = t("We couldn't find an order with that code. Check it and try again.");
    showErrors(form, error);
  }
}

function render(order, quiet) {
  const currentIndex = STEPS.findIndex((s) => s.status === order.status);
  const cancelled = order.status === "Cancelled";

  const steps = STEPS.map((step, i) => {
    const cls = cancelled ? "" : i < currentIndex ? "is-done" : i === currentIndex ? "is-current" : "";
    return `<li class="${cls}"><span class="step-icon"><span class="material-symbols-rounded" aria-hidden="true">${step.icon}</span></span>${step.label}</li>`;
  }).join("");

  const bannerStyle = cancelled
    ? "background:var(--c-error-bg);color:var(--c-error)"
    : order.status === "Ready"
      ? "background:var(--c-mint);color:var(--c-on-mint)"
      : "background:var(--c-honey-soft);color:var(--c-on-honey)";

  result.innerHTML = `
    <div class="${quiet ? "" : "checkout-step"}" style="margin-top:var(--space-5)">
      <div style="display:flex;justify-content:space-between;flex-wrap:wrap;gap:var(--space-2);align-items:baseline">
        <h2 style="font-size:var(--fs-xl);margin:0">${t("Order")} <span class="code" style="font-size:var(--fs-md)">${escapeHtml(order.trackingCode)}</span></h2>
        <span class="muted">${escapeHtml(order.customerFirstName)} · ${order.type === "DineIn" ? t("Dine in") : t("Take away")} · ${formatDateTime(order.createdAt)}</span>
      </div>
      ${cancelled ? "" : `<ol class="status-stepper" aria-label="${t("Order progress")}">${steps}</ol>`}
      <div class="status-banner" style="${bannerStyle};${cancelled ? "margin-top:var(--space-5)" : ""}">
        <span class="material-symbols-rounded" aria-hidden="true">${cancelled ? "cancel" : STEPS[currentIndex].icon}</span>
        <span>${MESSAGES[order.status]}</span>
      </div>
      <ul class="order-lines" style="margin-top:var(--space-5)">
        ${order.items.map((i) => `<li><span>${i.quantity} × ${escapeHtml(i.menuItemName)}</span><span>${formatMoney(i.subtotal)}</span></li>`).join("")}
        <li style="border:0;font-weight:800"><span>${t("Total")}</span><span class="price" style="font-size:var(--fs-lg)">${formatMoney(order.total)}</span></li>
      </ul>
      ${cancelled || order.status === "Completed" ? "" : `<p class="muted" style="margin:var(--space-3) 0 0;font-size:var(--fs-sm)"><span class="material-symbols-rounded" style="font-size:16px;vertical-align:-3px" aria-hidden="true">autorenew</span> ${t("Updates every 15 seconds")}</p>`}
    </div>`;
}
