import { escapeHtml } from "../core/format.js";
import { t } from "../i18n/i18n.js";

let host;

function getHost() {
  if (!host) {
    host = document.createElement("div");
    host.className = "snackbar-host";
    host.setAttribute("role", "status");
    host.setAttribute("aria-live", "polite");
    document.body.append(host);
  }
  return host;
}

/**
 * Material snackbar.
 * toast("Added to cart", { icon: "shopping_bag", action: { label: "View", onClick } })
 */
export function toast(message, { icon = "check_circle", type = "info", action, duration = 4000 } = {}) {
  const el = document.createElement("div");
  el.className = `snackbar${type === "error" ? " snackbar--error" : ""}`;
  el.innerHTML = `
    <span class="material-symbols-rounded icon-filled" aria-hidden="true">${type === "error" ? "error" : icon}</span>
    <span class="snackbar__text">${escapeHtml(message)}</span>
    ${action ? `<button class="btn btn--text btn--sm" type="button">${escapeHtml(action.label)}</button>` : ""}
  `;

  const dismiss = () => {
    el.classList.add("is-leaving");
    el.addEventListener("animationend", () => el.remove(), { once: true });
  };

  if (action) {
    el.querySelector("button").addEventListener("click", () => {
      action.onClick();
      dismiss();
    });
  }

  const container = getHost();
  // Keep at most 3 on screen.
  while (container.children.length >= 3) container.firstElementChild.remove();
  container.append(el);
  setTimeout(dismiss, duration);
}

export const toastError = (error) =>
  toast(error?.message ?? t("Something went wrong. Please try again."), { type: "error", duration: 6000 });
