import { API_BASE_URL } from "../config.js";
import { t } from "../i18n/i18n.js";

/**
 * Live stock from the server (Server-Sent Events).
 * One connection per page, shared by everything that calls onStockChange().
 * The browser reconnects by itself; the server then sends a fresh snapshot, so nothing is missed.
 */
const listeners = new Set();
const statusListeners = new Set();
const levels = new Map(); // id -> { id, stock, isAvailable }
let source = null;
let status = "connecting";

/** callback(changes, type) where changes = [{ id, stock, isAvailable }] and type = "snapshot" | "stock". */
export function onStockChange(callback) {
  listeners.add(callback);
  connect();
  if (levels.size) callback([...levels.values()], "snapshot");
  return () => listeners.delete(callback);
}

/** callback("connecting" | "live" | "reconnecting") */
export function onStockStatus(callback) {
  statusListeners.add(callback);
  callback(status);
  return () => statusListeners.delete(callback);
}

export const stockOf = (id) => levels.get(id);

function connect() {
  if (source || !("EventSource" in window)) return;
  source = new EventSource(`${API_BASE_URL}/api/menuitems/stock/stream`);

  const handle = (event) => {
    const changes = JSON.parse(event.data);
    changes.forEach((c) => levels.set(c.id, c));
    setStatus("live");
    listeners.forEach((fn) => fn(changes, event.type));
  };
  source.addEventListener("snapshot", handle);
  source.addEventListener("stock", handle);
  source.addEventListener("ping", () => setStatus("live"));
  source.onerror = () => setStatus("reconnecting");
}

function setStatus(next) {
  if (next === status) return;
  status = next;
  statusListeners.forEach((fn) => fn(status));
}

/** Text and style for a stock level, shared by cards, the item dialog and the cart. */
export function describeStock(item) {
  if (!item.isAvailable || item.stock <= 0) return { tone: "out", text: t("Sold out · back soon"), short: t("Sold out") };
  const short = t("{count} left", { count: item.stock });
  if (item.stock <= 5) return { tone: "low", text: t("Only {count} left", { count: item.stock }), short };
  return { tone: "ok", text: t("{count} in stock", { count: item.stock }), short };
}
