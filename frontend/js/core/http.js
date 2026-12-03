import { API_BASE_URL } from "../config.js";
import { lang, t } from "../i18n/i18n.js";

/** Error thrown for any non-2xx response. Carries the API's Problem Details. */
export class ApiError extends Error {
  constructor(message, status, fieldErrors = {}) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.fieldErrors = fieldErrors;
  }
}

/**
 * Small wrapper around fetch for JSON REST APIs.
 * Reads RFC 7807 Problem Details so pages can show the server's own error messages.
 */
export class HttpClient {
  #baseUrl;
  #getHeaders;

  constructor(baseUrl = API_BASE_URL, getHeaders = () => ({})) {
    this.#baseUrl = baseUrl;
    this.#getHeaders = getHeaders;
  }

  get(path, query) {
    return this.#request("GET", this.#withQuery(path, query));
  }

  post(path, body) {
    return this.#request("POST", path, body);
  }

  put(path, body) {
    return this.#request("PUT", path, body);
  }

  patch(path, body) {
    return this.#request("PATCH", path, body);
  }

  delete(path) {
    return this.#request("DELETE", path);
  }

  #withQuery(path, query = {}) {
    const params = new URLSearchParams();
    for (const [key, value] of Object.entries(query)) {
      if (value !== undefined && value !== null && value !== "") params.set(key, value);
    }
    const qs = params.toString();
    return qs ? `${path}?${qs}` : path;
  }

  async #request(method, path, body) {
    let response;
    try {
      response = await fetch(this.#baseUrl + path, {
        method,
        headers: {
          Accept: "application/json",
          // The API answers in this language (menu items, categories, error messages).
          "Accept-Language": lang,
          ...(body !== undefined ? { "Content-Type": "application/json" } : {}),
          ...this.#getHeaders(),
        },
        body: body !== undefined ? JSON.stringify(body) : undefined,
      });
    } catch {
      throw new ApiError(t("Can't reach the café server. Please try again in a moment."), 0);
    }

    if (response.status === 204) return null;

    const isJson = response.headers.get("content-type")?.includes("json");
    const data = isJson ? await response.json() : null;

    if (!response.ok) {
      throw new ApiError(
        data?.detail ?? data?.title ?? t("Request failed ({status})", { status: response.status }),
        response.status,
        normalizeFieldErrors(data?.errors),
      );
    }
    return data;
  }
}

/** ASP.NET returns { "CustomerName": ["..."] }. Pages use camelCase field names. */
function normalizeFieldErrors(errors = {}) {
  const result = {};
  for (const [key, messages] of Object.entries(errors ?? {})) {
    const name = key.replace(/^\$\./, "").split(".").pop();
    const camel = name.charAt(0).toLowerCase() + name.slice(1);
    result[camel] = Array.isArray(messages) ? messages[0] : String(messages);
  }
  return result;
}
