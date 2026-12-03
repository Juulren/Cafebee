import { ApiError } from "../core/http.js";
import { t } from "../i18n/i18n.js";
import { validateForm } from "./validation.js";

export { enableLiveValidation } from "./validation.js";

/** Reads a form into a plain object. Numbers stay numbers when the input is type="number". */
export function readForm(form) {
  const data = {};
  for (const el of form.elements) {
    if (!el.name || el.disabled) continue;
    if (el.type === "radio") {
      if (el.checked) data[el.name] = el.value;
    } else if (el.type === "checkbox") {
      data[el.name] = el.checked;
    } else if (el.type === "number") {
      data[el.name] = el.value === "" ? null : Number(el.value);
    } else {
      data[el.name] = el.value.trim();
    }
  }
  return data;
}

export function clearErrors(form) {
  form.querySelectorAll(".field.has-error").forEach((field) => field.classList.remove("has-error"));
  form.querySelectorAll("[aria-invalid]").forEach((el) => el.removeAttribute("aria-invalid"));
  const alert = form.querySelector(".form-alert");
  if (alert) alert.hidden = true;
}

/**
 * Shows errors from the API next to each field (validation errors),
 * or in the form's alert box (business rule errors like "fully booked").
 */
export function showErrors(form, error) {
  clearErrors(form);
  let shownOnField = false;

  const fieldErrors = error instanceof ApiError ? error.fieldErrors : {};
  for (const [name, message] of Object.entries(fieldErrors)) {
    const field = form.elements[name]?.closest?.(".field");
    if (!field) continue;
    field.classList.add("has-error");
    const slot = field.querySelector(".field__error");
    // Prefer the field's own (translated) message over the API's English validation text.
    const own = form.elements[name].dataset?.error;
    if (slot) slot.textContent = own ? t(own) : message;
    shownOnField = true;
  }

  const alert = form.querySelector(".form-alert");
  if (alert) {
    alert.querySelector("span:last-child").textContent = shownOnField
      ? t("Please check the highlighted fields.")
      : (error?.message ?? t("Something went wrong. Please try again."));
    alert.hidden = false;
  }

  form.querySelector(".has-error .field__input")?.focus();
}

/** Checks every field before sending (see js/ui/validation.js for the rules). */
export function validateLocally(form) {
  clearErrors(form);
  return validateForm(form);
}

/** Shows a spinner on the submit button while an async action runs. */
export async function withLoading(button, action) {
  button.classList.add("is-loading");
  button.setAttribute("aria-busy", "true");
  try {
    return await action();
  } finally {
    button.classList.remove("is-loading");
    button.removeAttribute("aria-busy");
  }
}
