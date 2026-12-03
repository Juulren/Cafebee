import { CAFE } from "../config.js";
import { locale } from "../i18n/i18n.js";

// "narrowSymbol" shows "$3.50" in every language instead of "US$" or "USD".
const money = new Intl.NumberFormat(locale, { style: "currency", currency: CAFE.currency, currencyDisplay: "narrowSymbol" });

export const formatMoney = (value) => money.format(value ?? 0);

/** "2026-12-20" -> "Sunday, December 20" */
export function formatDate(isoDate, options = { weekday: "long", month: "long", day: "numeric" }) {
  const [y, m, d] = isoDate.split("-").map(Number);
  return new Date(y, m - 1, d).toLocaleDateString(locale, options);
}

/** "14:30:00" -> "2:30 PM" */
export function formatTime(time) {
  const [h, m] = time.split(":").map(Number);
  return new Date(2000, 0, 1, h, m).toLocaleTimeString(locale, { hour: "numeric", minute: "2-digit" });
}

/** ISO timestamp -> "Dec 3, 9:41 AM" */
export function formatDateTime(iso) {
  return new Date(iso).toLocaleString(locale, {
    month: "short",
    day: "numeric",
    hour: "numeric",
    minute: "2-digit",
  });
}

/** "2 minutes ago", "3 days ago" */
export function timeAgo(iso) {
  const seconds = Math.round((new Date(iso).getTime() - Date.now()) / 1000);
  const rtf = new Intl.RelativeTimeFormat(locale, { numeric: "auto" });
  const units = [
    ["year", 31536000],
    ["month", 2592000],
    ["week", 604800],
    ["day", 86400],
    ["hour", 3600],
    ["minute", 60],
  ];
  for (const [unit, size] of units) {
    if (Math.abs(seconds) >= size) return rtf.format(Math.round(seconds / size), unit);
  }
  return rtf.format(0, "minute");
}

/** Local date as "YYYY-MM-DD" (for <input type="date">). */
export function toIsoDate(date = new Date()) {
  const pad = (n) => String(n).padStart(2, "0");
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

/** Escapes text before putting it into HTML. Always use it for data that comes from users. */
export function escapeHtml(value) {
  return String(value ?? "")
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;")
    .replaceAll("'", "&#39;");
}

export const initials = (name) =>
  name
    .split(/\s+/)
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0].toUpperCase())
    .join("");

/** Weekday name in the visitor's language. 0 = Sunday. */
export function weekdayName(day) {
  // 2026-11-29 was a Sunday.
  return new Date(2026, 10, 29 + day).toLocaleDateString(locale, { weekday: "long" });
}
