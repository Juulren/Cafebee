import { CAFE, PHOTOS, photo } from "../config.js";
import { reservationsApi } from "../core/api.js";
import { escapeHtml, formatDate, formatTime, toIsoDate } from "../core/format.js";
import { initLayout } from "../ui/layout.js";
import { readForm, showErrors, validateLocally, withLoading, clearErrors } from "../ui/forms.js";
import { confirmDialog } from "../ui/dialog.js";
import { toast } from "../ui/toast.js";
import { t } from "../i18n/i18n.js";

initLayout({ page: "reservations" });
document.querySelectorAll("[data-photo]").forEach((img) => (img.src = photo(PHOTOS[img.dataset.photo], 1600)));

const form = document.querySelector("[data-booking-form]");
const dateInput = form.elements.date;
const timeSelect = form.elements.time;
const partyInput = form.elements.partySize;
const { firstSlot, lastSlot, stepMinutes, maxPartySize } = CAFE.reservations;
const MAX_DAYS_AHEAD = 60;

// --- Date & time pickers ---
const today = new Date();
const maxDate = new Date();
maxDate.setDate(today.getDate() + MAX_DAYS_AHEAD);
dateInput.min = toIsoDate(today);
dateInput.max = toIsoDate(maxDate);
dateInput.value = toIsoDate(today);
renderTimeSlots();
dateInput.addEventListener("change", renderTimeSlots);

/** Half-hour slots during opening hours. Slots that already passed today are disabled. */
function renderTimeSlots() {
  const toMin = (t) => Number(t.slice(0, 2)) * 60 + Number(t.slice(3, 5));
  const isToday = dateInput.value === toIsoDate(new Date());
  const nowMin = new Date().getHours() * 60 + new Date().getMinutes();
  const previous = timeSelect.value;

  const options = [];
  for (let m = toMin(firstSlot); m <= toMin(lastSlot); m += stepMinutes) {
    const value = `${String(Math.floor(m / 60)).padStart(2, "0")}:${String(m % 60).padStart(2, "0")}`;
    const past = isToday && m <= nowMin + 15;
    options.push(`<option value="${value}" ${past ? "disabled" : ""}>${formatTime(value)}${past ? ` ${t("(passed)")}` : ""}</option>`);
  }
  timeSelect.innerHTML = options.join("");

  const firstOpen = [...timeSelect.options].find((o) => !o.disabled);
  if (!firstOpen) {
    // Too late to book today: jump to tomorrow.
    const tomorrow = new Date();
    tomorrow.setDate(tomorrow.getDate() + 1);
    dateInput.value = toIsoDate(tomorrow);
    renderTimeSlots();
    return;
  }
  const keep = [...timeSelect.options].find((o) => o.value === previous && !o.disabled);
  timeSelect.value = keep ? previous : firstOpen.value;
}

// --- Party size stepper ---
const partyValue = document.querySelector("[data-party-value]");
document.querySelectorAll("[data-party]").forEach((button) =>
  button.addEventListener("click", () => {
    const next = Math.min(maxPartySize, Math.max(1, Number(partyInput.value) + Number(button.dataset.party)));
    partyInput.value = next;
    partyValue.textContent = next;
    if (next === maxPartySize && Number(button.dataset.party) > 0) {
      toast(t("For more than {count} guests, please contact us.", { count: maxPartySize }), { icon: "groups" });
    }
  }),
);

// --- Booking ---
form.addEventListener("submit", (event) => {
  event.preventDefault();
  if (!validateLocally(form)) return;
  const data = readForm(form);

  withLoading(form.querySelector("[type=submit]"), async () => {
    try {
      const booking = await reservationsApi.book({
        customerName: data.customerName,
        email: data.email,
        phone: data.phone,
        date: data.date,
        time: data.time,
        partySize: Number(data.partySize),
        notes: data.notes || null,
      });
      showBooked(booking);
    } catch (error) {
      showErrors(form, error);
    }
  });
});

function showBooked(booking) {
  const done = document.querySelector('[data-booking-step="done"]');
  done.innerHTML = `
    <div class="success-box checkout-step">
      <span class="check material-symbols-rounded" aria-hidden="true">event_available</span>
      <h2 style="font-size:var(--fs-2xl);margin:0">${t("You're booked, {name}!", { name: escapeHtml(booking.customerName.split(" ")[0]) })}</h2>
      <p class="muted" style="margin:0;max-width:40ch">${t("We'll confirm by phone or email soon. Save this code to check or cancel your booking.")}</p>
      <span class="code">${escapeHtml(booking.code)}</span>
      ${ticket(booking)}
      <button class="btn btn--tonal" type="button" data-book-another>${t("Make another booking")}</button>
    </div>`;
  document.querySelector('[data-booking-step="form"]').hidden = true;
  done.hidden = false;
  done.scrollIntoView({ behavior: "smooth", block: "center" });

  done.querySelector("[data-book-another]").addEventListener("click", () => {
    form.reset();
    clearErrors(form);
    partyInput.value = 2;
    partyValue.textContent = 2;
    dateInput.value = toIsoDate(new Date());
    renderTimeSlots();
    done.hidden = true;
    document.querySelector('[data-booking-step="form"]').hidden = false;
  });
}

function ticket(booking) {
  const statusPill = {
    Pending: `<span class="pill pill--honey">${t("Waiting for confirmation")}</span>`,
    Confirmed: `<span class="pill pill--mint">${t("Confirmed")}</span>`,
    Cancelled: `<span class="pill pill--error">${t("Cancelled")}</span>`,
  }[booking.status];
  return `
    <div class="booking-ticket" style="width:100%;text-align:left">
      <dl>
        <dt>${t("Name")}</dt><dd>${escapeHtml(booking.customerName)}</dd>
        <dt>${t("Date")}</dt><dd>${formatDate(booking.date)}</dd>
        <dt>${t("Time")}</dt><dd>${formatTime(booking.time)}</dd>
        <dt>${t("Guests")}</dt><dd>${booking.partySize}</dd>
        <dt>${t("Status")}</dt><dd>${statusPill}</dd>
      </dl>
    </div>`;
}

// --- Look up / cancel ---
const lookupForm = document.querySelector("[data-lookup-form]");
const lookupResult = document.querySelector("[data-lookup-result]");

lookupForm.addEventListener("submit", (event) => {
  event.preventDefault();
  if (!validateLocally(lookupForm)) return;
  withLoading(lookupForm.querySelector("[type=submit]"), () => lookup(lookupForm.elements.code.value.trim().toUpperCase()));
});

async function lookup(code) {
  try {
    const booking = await reservationsApi.findByCode(code);
    renderLookup(booking);
  } catch (error) {
    lookupResult.innerHTML = "";
    if (error.status === 404) error.message = t("No booking found with that code.");
    showErrors(lookupForm, error);
  }
}

function renderLookup(booking) {
  const canCancel = booking.status !== "Cancelled";
  lookupResult.innerHTML = `
    <div class="checkout-step">
      ${ticket(booking)}
      ${canCancel ? `<button class="btn btn--outlined btn--block" type="button" data-cancel style="margin-top:var(--space-3);--btn-fg:var(--c-error)">
        <span class="material-symbols-rounded" aria-hidden="true">event_busy</span><span>${t("Cancel this booking")}</span></button>` : ""}
    </div>`;

  lookupResult.querySelector("[data-cancel]")?.addEventListener("click", async (event) => {
    const button = event.currentTarget; // currentTarget is null after the await below
    const ok = await confirmDialog({
      title: t("Cancel your booking?"),
      message: t("Your table for {count} on {date} at {time} will be released.", { count: booking.partySize, date: formatDate(booking.date), time: formatTime(booking.time) }),
      confirmLabel: t("Yes, cancel it"),
      danger: true,
      icon: "event_busy",
    });
    if (!ok) return;
    await withLoading(button, async () => {
      try {
        renderLookup(await reservationsApi.cancelByCode(booking.code));
        toast(t("Your booking was cancelled."), { icon: "event_busy" });
      } catch (error) {
        showErrors(lookupForm, error);
      }
    });
  });
}
