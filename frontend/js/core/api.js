import { HttpClient } from "./http.js";

/**
 * One object per REST resource. Each page imports only what it needs.
 * Staff-only calls take an HttpClient that sends the X-Admin-Key header (see pages/admin.js).
 */
const publicClient = new HttpClient();

/** Builds the standard CRUD calls for a resource. */
export function createResource(path, client = publicClient) {
  return {
    list: (query) => client.get(path, query),
    get: (id) => client.get(`${path}/${id}`),
    create: (body) => client.post(path, body),
    update: (id, body) => client.put(`${path}/${id}`, body),
    remove: (id) => client.delete(`${path}/${id}`),
  };
}

export const categoriesApi = createResource("/api/categories");

export const menuApi = {
  ...createResource("/api/menuitems"),
  stock: () => publicClient.get("/api/menuitems/stock"),
};

export const ordersApi = {
  place: (order) => publicClient.post("/api/orders", order),
  track: (code) => publicClient.get(`/api/orders/track/${encodeURIComponent(code)}`),
};

export const reservationsApi = {
  book: (reservation) => publicClient.post("/api/reservations", reservation),
  findByCode: (code) => publicClient.get(`/api/reservations/code/${encodeURIComponent(code)}`),
  cancelByCode: (code) => publicClient.patch(`/api/reservations/code/${encodeURIComponent(code)}/cancel`),
};

export const reviewsApi = {
  listApproved: () => publicClient.get("/api/reviews"),
  summary: () => publicClient.get("/api/reviews/summary"),
  submit: (review) => publicClient.post("/api/reviews", review),
};

export const contactApi = {
  send: (message) => publicClient.post("/api/contactmessages", message),
};
