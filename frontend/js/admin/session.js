import { HttpClient } from "../core/http.js";
import { createResource } from "../core/api.js";

const STORAGE_KEY = "cafebee.adminKey";

/** The admin key lives in sessionStorage: it's forgotten when the browser tab closes. */
export const session = {
  get key() {
    return sessionStorage.getItem(STORAGE_KEY);
  },
  save(key) {
    sessionStorage.setItem(STORAGE_KEY, key);
  },
  clear() {
    sessionStorage.removeItem(STORAGE_KEY);
  },
};

const client = new HttpClient(undefined, () => ({ "X-Admin-Key": session.key ?? "" }));

/** Staff-only API calls. Every request sends the X-Admin-Key header. */
export const adminApi = {
  stats: () => client.get("/api/stats"),
  categories: createResource("/api/categories", client),
  menu: {
    ...createResource("/api/menuitems", client),
    restock: (id, stock) => client.patch(`/api/menuitems/${id}/stock`, { stock }),
  },
  orders: {
    ...createResource("/api/orders", client),
    setStatus: (id, status) => client.patch(`/api/orders/${id}/status`, { status }),
  },
  reservations: {
    ...createResource("/api/reservations", client),
    setStatus: (id, status) => client.patch(`/api/reservations/${id}/status`, { status }),
  },
  reviews: {
    ...createResource("/api/reviews", client),
    list: () => client.get("/api/reviews/all"),
  },
  messages: createResource("/api/contactmessages", client),
};

/** Checks a key by calling a staff-only endpoint with it. Throws ApiError(401) if it's wrong. */
export async function verifyKey(key) {
  await new HttpClient(undefined, () => ({ "X-Admin-Key": key })).get("/api/stats");
}
