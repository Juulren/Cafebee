import { adminApi } from "../session.js";
import { escapeHtml, formatDate, formatTime, toIsoDate } from "../../core/format.js";
import { openFormDialog } from "../formDialog.js";
import { confirmDialog } from "../../ui/dialog.js";
import { toast } from "../../ui/toast.js";

const FILTERS = ["Upcoming", "Pending", "Confirmed", "Cancelled", "All"];
let filter = "Upcoming";

const FIELDS = [
  { name: "customerName", label: "Guest name", required: true, minLength: 2, maxLength: 80 },
  { name: "phone", label: "Phone", type: "tel", required: true, maxLength: 30 },
  { name: "email", label: "Email", type: "email", required: true, maxLength: 120, full: true },
  { name: "date", label: "Date", type: "date", required: true },
  { name: "time", label: "Time", type: "time", required: true, min: "08:00", max: "19:00", step: 900 },
  { name: "partySize", label: "Guests", type: "number", required: true, min: 1, max: 12 },
  { name: "notes", label: "Notes", type: "textarea", maxLength: 300 },
];

export const reservationsView = {
  id: "reservations",
  label: "Bookings",
  icon: "event_seat",
  primaryAction: { label: "New booking", icon: "add", run: (refresh) => editReservation(null, refresh) },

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
        <div class="chip-row" role="toolbar" aria-label="Filter bookings">
          ${FILTERS.map((f) => `<button class="chip" type="button" data-filter="${f}" aria-pressed="${f === filter}">${f}</button>`).join("")}
        </div>
      </div>
      ${
        visible.length
          ? `<div class="table-wrap"><table class="data-table">
          <thead><tr><th>When</th><th>Guest</th><th class="num">Guests</th><th>Notes</th><th>Status</th><th class="actions">Actions</th></tr></thead>
          <tbody>${visible.map(row).join("")}</tbody></table></div>`
          : `<div class="empty-state"><span class="material-symbols-rounded" aria-hidden="true">event_available</span><h3>No bookings here</h3></div>`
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
      <td data-label="When"><div class="cell-title">${formatDate(r.date, { weekday: "short", month: "short", day: "numeric" })}</div><div class="cell-sub">${formatTime(r.time)}</div></td>
      <td data-label="Guest"><div class="cell-title">${escapeHtml(r.customerName)}</div><div class="cell-sub">${escapeHtml(r.phone)} · ${escapeHtml(r.email)}</div></td>
      <td data-label="Guests" class="num">${r.partySize}</td>
      <td data-label="Notes" class="cell-sub" style="max-width:220px">${escapeHtml(r.notes ?? "—")}</td>
      <td data-label="Status"><span class="pill status-pill" data-status="${r.status}">${r.status}</span><div class="cell-sub">${escapeHtml(r.code)}</div></td>
      <td class="actions">
        ${r.status === "Pending" ? `<button class="btn btn--sm btn--primary" type="button" data-action="confirm">Confirm</button>` : ""}
        <button class="icon-btn icon-btn--sm" type="button" data-action="edit" aria-label="Edit booking" title="Edit"><span class="material-symbols-rounded" aria-hidden="true">edit</span></button>
        ${r.status !== "Cancelled" ? `<button class="icon-btn icon-btn--sm" type="button" data-action="cancel" aria-label="Cancel booking" title="Cancel"><span class="material-symbols-rounded" aria-hidden="true">event_busy</span></button>` : ""}
        <button class="icon-btn icon-btn--sm" type="button" data-action="delete" aria-label="Delete booking" title="Delete"><span class="material-symbols-rounded" aria-hidden="true">delete</span></button>
      </td>
    </tr>`;
}

async function onAction(action, r, refresh) {
  if (action === "confirm") {
    await adminApi.reservations.setStatus(r.id, "Confirmed");
    toast(`Booking for ${r.customerName} confirmed`, { icon: "event_available" });
  } else if (action === "cancel") {
    const ok = await confirmDialog({ title: "Cancel this booking?", message: `${r.customerName}, ${r.partySize} guests on ${formatDate(r.date)} at ${formatTime(r.time)}.`, confirmLabel: "Cancel booking", danger: true, icon: "event_busy" });
    if (!ok) return;
    await adminApi.reservations.setStatus(r.id, "Cancelled");
    toast("Booking cancelled", { icon: "event_busy" });
  } else if (action === "edit") {
    return editReservation(r, refresh);
  } else if (action === "delete") {
    const ok = await confirmDialog({ title: "Delete this booking?", message: "This can't be undone.", confirmLabel: "Delete", danger: true, icon: "delete" });
    if (!ok) return;
    await adminApi.reservations.remove(r.id);
    toast("Booking deleted", { icon: "delete" });
  }
  refresh();
}

async function editReservation(r, refresh) {
  const values = r ? { ...r, time: r.time.slice(0, 5) } : { date: toIsoDate(), time: "10:00", partySize: 2 };
  const saved = await openFormDialog({
    title: r ? `Edit booking ${r.code}` : "New booking",
    icon: r ? "edit_calendar" : "calendar_add_on",
    fields: FIELDS,
    values,
    submitLabel: r ? "Save" : "Create booking",
    onSubmit: (v) => (r ? adminApi.reservations.update(r.id, v) : adminApi.reservations.create(v)),
  });
  if (saved) {
    toast(r ? "Booking updated" : "Booking created", { icon: "event_available" });
    refresh();
  }
}
