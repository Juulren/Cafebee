import { adminApi } from "../session.js";
import { escapeHtml, formatDate, formatTime, toIsoDate } from "../../core/format.js";
import { openFormDialog } from "../formDialog.js";
import { confirmDialog } from "../../ui/dialog.js";
import { toast } from "../../ui/toast.js";
import { t } from "../../i18n/i18n.js";

const FILTERS = ["Upcoming", "Pending", "Confirmed", "Cancelled", "All"];
let filter = "Upcoming";

const FIELDS = [
  { name: "customerName", label: "Guest name", required: true, minLength: 2, maxLength: 80, rule: "name" },
  { name: "phone", label: "Phone", type: "tel", required: true, maxLength: 30, rule: "phone" },
  { name: "email", label: "Email", type: "email", required: true, maxLength: 120, full: true, rule: "email", inputmode: "email" },
  { name: "date", label: "Date", type: "date", required: true, min: toIsoDate() },
  { name: "time", label: "Time", type: "time", required: true, min: "08:00", max: "19:00", step: 900 },
  { name: "partySize", label: "Guests", type: "number", required: true, min: 1, max: 12 },
  { name: "notes", label: "Notes", type: "textarea", maxLength: 300 },
];

export const reservationsView = {
  id: "reservations",
  label: t("Bookings"),
  icon: "event_seat",
  primaryAction: { label: t("New booking"), icon: "add", run: (refresh) => editReservation(null, refresh) },

  async render(container) {
    const all = await adminApi.reservations.list();
    const today = toIsoDate();
    const matches = {
      Upcoming: (r) => r.date >= today && r.status !== "Cancelled",
      All: () => true,
    };
    const visible = all.filter(matches[filter] ?? ((r) => r.status === filter));

    container.innerHTML = `
      <div class="panel-toolbar">
        <div class="chip-row" role="toolbar" aria-label="${t("Filter bookings")}">
          ${FILTERS.map((f) => `<button class="chip" type="button" data-filter="${f}" aria-pressed="${f === filter}">${t(f)}</button>`).join("")}
        </div>
      </div>
      ${
        visible.length
          ? `<div class="table-wrap"><table class="data-table">
          <thead><tr><th>${t("When")}</th><th>${t("Guest")}</th><th class="num">${t("Guests")}</th><th>${t("Notes")}</th><th>${t("Status")}</th><th class="actions">${t("Actions")}</th></tr></thead>
          <tbody>${visible.map(row).join("")}</tbody></table></div>`
          : `<div class="empty-state"><span class="material-symbols-rounded" aria-hidden="true">event_available</span><h3>${t("No bookings here")}</h3></div>`
      }`;

    const refresh = () => this.render(container);
    container.querySelector(".chip-row").addEventListener("click", (event) => {
      const chip = event.target.closest("[data-filter]");
      if (!chip) return;
      filter = chip.dataset.filter;
      refresh();
    });
    container.querySelector("tbody")?.addEventListener("click", async (event) => {
      const button = event.target.closest("[data-action]");
      if (!button) return;
      const reservation = all.find((r) => r.id === Number(button.closest("tr").dataset.id));
      await onAction(button.dataset.action, reservation, refresh);
    });
  },
};

function row(r, i) {
  return `
    <tr data-id="${r.id}" style="--i:${i}">
      <td data-label="${t("When")}"><div class="cell-title">${formatDate(r.date, { weekday: "short", month: "short", day: "numeric" })}</div><div class="cell-sub">${formatTime(r.time)}</div></td>
      <td data-label="${t("Guest")}"><div class="cell-title">${escapeHtml(r.customerName)}</div><div class="cell-sub">${escapeHtml(r.phone)} · ${escapeHtml(r.email)}</div></td>
      <td data-label="${t("Guests")}" class="num">${r.partySize}</td>
      <td data-label="${t("Notes")}" class="cell-sub" style="max-width:220px">${escapeHtml(r.notes ?? "—")}</td>
      <td data-label="${t("Status")}"><span class="pill status-pill" data-status="${r.status}">${t(r.status)}</span><div class="cell-sub">${escapeHtml(r.code)}</div></td>
      <td class="actions">
        ${r.status === "Pending" ? `<button class="btn btn--sm btn--primary" type="button" data-action="confirm">${t("Confirm")}</button>` : ""}
        <button class="icon-btn icon-btn--sm" type="button" data-action="edit" aria-label="${t("Edit booking")}" title="${t("Edit")}"><span class="material-symbols-rounded" aria-hidden="true">edit</span></button>
        ${r.status !== "Cancelled" ? `<button class="icon-btn icon-btn--sm" type="button" data-action="cancel" aria-label="${t("Cancel booking")}" title="${t("Cancel")}"><span class="material-symbols-rounded" aria-hidden="true">event_busy</span></button>` : ""}
        <button class="icon-btn icon-btn--sm" type="button" data-action="delete" aria-label="${t("Delete booking")}" title="${t("Delete")}"><span class="material-symbols-rounded" aria-hidden="true">delete</span></button>
      </td>
    </tr>`;
}

async function onAction(action, r, refresh) {
  if (action === "confirm") {
    await adminApi.reservations.setStatus(r.id, "Confirmed");
    toast(t("Booking for {name} confirmed", { name: r.customerName }), { icon: "event_available" });
  } else if (action === "cancel") {
    const ok = await confirmDialog({ title: t("Cancel this booking?"), message: t("{name}, {count} guests on {date} at {time}.", { name: r.customerName, count: r.partySize, date: formatDate(r.date), time: formatTime(r.time) }), confirmLabel: t("Cancel booking"), danger: true, icon: "event_busy" });
    if (!ok) return;
    await adminApi.reservations.setStatus(r.id, "Cancelled");
    toast(t("Booking cancelled"), { icon: "event_busy" });
  } else if (action === "edit") {
    return editReservation(r, refresh);
  } else if (action === "delete") {
    const ok = await confirmDialog({ title: t("Delete this booking?"), message: t("This can't be undone."), confirmLabel: t("Delete"), danger: true, icon: "delete" });
    if (!ok) return;
    await adminApi.reservations.remove(r.id);
    toast(t("Booking deleted"), { icon: "delete" });
  }
  refresh();
}

async function editReservation(r, refresh) {
  const values = r ? { ...r, time: r.time.slice(0, 5) } : { date: toIsoDate(), time: "10:00", partySize: 2 };
  const saved = await openFormDialog({
    title: r ? t("Edit booking {code}", { code: r.code }) : t("New booking"),
    icon: r ? "edit_calendar" : "calendar_add_on",
    fields: FIELDS,
    values,
    submitLabel: r ? t("Save") : t("Create booking"),
    onSubmit: (v) => (r ? adminApi.reservations.update(r.id, v) : adminApi.reservations.create(v)),
  });
  if (saved) {
    toast(r ? "Booking updated" : "Booking created", { icon: "event_available" });
    refresh();
  }
}
