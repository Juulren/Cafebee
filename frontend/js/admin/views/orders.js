import { adminApi } from "../session.js";
import { escapeHtml, formatMoney, formatDateTime, timeAgo } from "../../core/format.js";
import { openFormDialog } from "../formDialog.js";
import { confirmDialog } from "../../ui/dialog.js";
import { toast } from "../../ui/toast.js";
import { t } from "../../i18n/i18n.js";

const FILTERS = [
  { id: "active", label: t("In progress"), match: (o) => ["Pending", "Preparing", "Ready"].includes(o.status) },
  { id: "Pending", label: t("New"), match: (o) => o.status === "Pending" },
  { id: "Preparing", label: t("Preparing"), match: (o) => o.status === "Preparing" },
  { id: "Ready", label: t("Ready"), match: (o) => o.status === "Ready" },
  { id: "Completed", label: t("Completed"), match: (o) => o.status === "Completed" },
  { id: "Cancelled", label: t("Cancelled"), match: (o) => o.status === "Cancelled" },
  { id: "all", label: t("All"), match: () => true },
];

/** The next step(s) staff can take for each status. Mirrors the rules in Order.cs. */
const NEXT = {
  Pending: [{ status: "Preparing", label: t("Start preparing"), icon: "coffee_maker", style: "btn--primary" }],
  Preparing: [{ status: "Ready", label: t("Mark ready"), icon: "notifications_active", style: "btn--primary" }],
  Ready: [{ status: "Completed", label: t("Picked up"), icon: "done_all", style: "btn--primary" }],
};

let filter = "active";

export const ordersView = {
  id: "orders",
  label: t("Orders"),
  icon: "receipt_long",
  refreshEvery: 20000,

  async render(container) {
    const orders = await adminApi.orders.list();
    const visible = orders.filter(FILTERS.find((f) => f.id === filter).match);

    container.innerHTML = `
      <div class="panel-toolbar">
        <div class="chip-row" role="toolbar" aria-label="${t("Filter orders")}">
          ${FILTERS.map((f) => `<button class="chip" type="button" data-filter="${f.id}" aria-pressed="${f.id === filter}">${f.label}
            <span class="muted">${orders.filter(f.match).length}</span></button>`).join("")}
        </div>
        <span class="muted" style="font-size:var(--fs-sm)"><span class="material-symbols-rounded" style="font-size:16px;vertical-align:-3px" aria-hidden="true">autorenew</span> ${t("Refreshes every 20 s")}</span>
      </div>
      ${
        visible.length
          ? `<div class="order-board">${visible.map(orderCard).join("")}</div>`
          : `<div class="empty-state"><span class="material-symbols-rounded" aria-hidden="true">coffee</span><h3>${t("No orders here")}</h3><p>${t("New orders from the website show up automatically.")}</p></div>`
      }`;

    container.querySelector(".chip-row").addEventListener("click", (event) => {
      const chip = event.target.closest("[data-filter]");
      if (!chip) return;
      filter = chip.dataset.filter;
      this.render(container);
    });

    container.querySelectorAll(".order-card").forEach((card) => {
      const order = orders.find((o) => o.id === Number(card.dataset.id));
      card.addEventListener("click", (event) => onAction(event, order, () => this.render(container)));
    });
  },
};

function orderCard(order, i) {
  const actions = (NEXT[order.status] ?? [])
    .map((a) => `<button class="btn btn--sm ${a.style}" type="button" data-next="${a.status}"><span class="material-symbols-rounded" aria-hidden="true">${a.icon}</span><span>${a.label}</span></button>`)
    .join("");
  const canCancel = ["Pending", "Preparing"].includes(order.status);
  const isFinal = ["Completed", "Cancelled"].includes(order.status);

  return `
    <article class="order-card" data-id="${order.id}" data-status="${order.status}" style="--i:${i}">
      <div class="order-card__head">
        <div>
          <div class="cell-title">${escapeHtml(order.customerName)}</div>
          <div class="cell-sub">${order.type === "DineIn" ? t("Table {number}", { number: order.tableNumber }) : t("Take away")} · ${escapeHtml(order.customerPhone)}</div>
        </div>
        <div style="text-align:right">
          <span class="pill status-pill" data-status="${order.status}">${t(order.status)}</span>
          <div class="cell-sub" title="${formatDateTime(order.createdAt)}">${timeAgo(order.createdAt)} · ${escapeHtml(order.trackingCode)}</div>
        </div>
      </div>
      <ul class="order-card__items">
        ${order.items.map((it) => `<li><span>${it.quantity} × ${escapeHtml(it.menuItemName)}</span><span>${formatMoney(it.subtotal)}</span></li>`).join("")}
        <li style="font-weight:800;border-top:1px dashed var(--c-line);margin-top:4px;padding-top:6px"><span>${t("Total")}</span><span>${formatMoney(order.total)}</span></li>
      </ul>
      ${order.notes ? `<p class="cell-sub" style="margin:0"><span class="material-symbols-rounded" style="font-size:14px;vertical-align:-2px" aria-hidden="true">sticky_note_2</span> ${escapeHtml(order.notes)}</p>` : ""}
      <div class="order-card__actions">
        ${actions}
        ${order.status === "Pending" ? `<button class="btn btn--sm btn--tonal" type="button" data-edit><span class="material-symbols-rounded" aria-hidden="true">edit</span><span>${t("Edit")}</span></button>` : ""}
        ${canCancel ? `<button class="btn btn--sm btn--text" type="button" data-next="Cancelled" style="--btn-fg:var(--c-error)">${t("Cancel")}</button>` : ""}
        ${isFinal ? `<button class="btn btn--sm btn--text" type="button" data-delete style="--btn-fg:var(--c-error)"><span class="material-symbols-rounded" aria-hidden="true">delete</span><span>${t("Delete")}</span></button>` : ""}
      </div>
    </article>`;
}

async function onAction(event, order, refresh) {
  const statusButton = event.target.closest("[data-next]");
  if (statusButton) {
    const next = statusButton.dataset.next;
    if (next === "Cancelled") {
      const ok = await confirmDialog({ title: t("Cancel this order?"), message: t("{name}'s order ({total}) will be cancelled and its items go back into stock.", { name: order.customerName, total: formatMoney(order.total) }), confirmLabel: t("Cancel order"), danger: true, icon: "cancel" });
      if (!ok) return;
    }
    await adminApi.orders.setStatus(order.id, next);
    toast(t("Order {code} → {status}", { code: order.trackingCode, status: t(next) }), { icon: "sync" });
    return refresh();
  }

  if (event.target.closest("[data-edit]")) {
    const saved = await openFormDialog({
      title: t("Edit order {code}", { code: order.trackingCode }),
      fields: [
        { name: "customerName", label: "Customer name", required: true, minLength: 2, maxLength: 80, rule: "name" },
        { name: "customerPhone", label: "Phone", type: "tel", required: true, maxLength: 30, rule: "phone" },
        { name: "type", label: "Type", type: "select", options: [{ value: "TakeAway", label: "Take away" }, { value: "DineIn", label: "Dine in" }] },
        { name: "tableNumber", label: "Table", type: "number", min: 1, max: 50, required: true, showWhen: { field: "type", equals: "DineIn" } },
        { name: "notes", label: "Notes", type: "textarea", maxLength: 300 },
      ],
      values: order,
      onSubmit: (values) =>
        adminApi.orders.update(order.id, {
          ...values,
          items: order.items.map((it) => ({ menuItemId: it.menuItemId, quantity: it.quantity })),
        }),
    });
    if (saved) {
      toast(t("Order updated"));
      refresh();
    }
    return;
  }

  if (event.target.closest("[data-delete]")) {
    const ok = await confirmDialog({ title: t("Delete this order?"), message: t("It will be removed from the history and the stats. This can't be undone."), confirmLabel: t("Delete"), danger: true, icon: "delete" });
    if (!ok) return;
    await adminApi.orders.remove(order.id);
    toast(t("Order deleted"), { icon: "delete" });
    refresh();
  }
}
