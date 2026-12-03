import { t } from "../i18n/i18n.js";
import { formatDate } from "../core/format.js";

/**
 * Input validation for every form on the site and in the staff dashboard.
 *
 * Fields opt in to a rule with data-rule="name|phone|email|code|url|icon". Each rule has:
 *   filter: removes characters that can never be valid, as you type or paste
 *   test:   checks the whole value when you leave the field or submit
 * The same rules are enforced by the API (backend/src/Cafebee.Api/Validation).
 *
 * Built-in constraints (required, minlength, maxlength, min, max, step, type) are checked too,
 * with messages in the visitor's language. data-error on a field overrides the message for
 * missing or too-short values.
 */
const digits = (v) => (v.match(/[0-9]/g) ?? []).length;

export const RULES = {
  name: {
    filter: (v) => v.replace(/[^\p{L}\p{M} .'’-]/gu, ""),
    test: (v) => /^\p{L}[\p{L}\p{M} .'’-]*$/u.test(v),
    message: "Use letters only (spaces, apostrophes, dots and hyphens are fine).",
  },
  phone: {
    filter: (v) => v.replace(/[^0-9+() .-]/g, ""),
    test: (v) => /^\+?[0-9 ().-]+$/.test(v) && digits(v) >= 7 && digits(v) <= 15,
    message: "Enter a valid phone number (7 to 15 digits).",
  },
  email: {
    filter: (v) => v.replace(/\s/g, ""),
    test: (v) => /^[^@\s]+@[^@\s.]+(\.[^@\s.]+)*\.[A-Za-z]{2,}$/.test(v),
    message: "Enter a valid email address.",
  },
  code: {
    filter: (v) => v.toUpperCase().replace(/[^A-Z0-9]/g, "").slice(0, 8),
    test: (v) => /^[A-Z0-9]{8}$/.test(v),
    message: "Codes have 8 letters and numbers.",
  },
  url: {
    filter: (v) => v.replace(/\s/g, ""),
    test: (v) => {
      try {
        const url = new URL(v);
        return (url.protocol === "https:" || url.protocol === "http:") && Boolean(url.hostname);
      } catch {
        return false;
      }
    },
    message: "Paste a valid image URL (starting with http or https).",
  },
  icon: {
    filter: (v) => v.toLowerCase().replace(/[^a-z0-9_]/g, ""),
    test: (v) => /^[a-z0-9_]{1,50}$/.test(v),
    message: "Use lowercase letters, numbers and underscores.",
  },
};

const isTextLike = (el) => el.matches("input:not([type=radio]):not([type=checkbox]):not([type=hidden]), textarea");
const isWholeNumber = (el) => el.type === "number" && !String(el.step || "1").includes(".");

/** The message to show for a field, or "" when it's valid. */
export function fieldError(el) {
  if (!el.willValidate || el.closest("[hidden]")) return "";
  const v = el.validity;
  const value = isTextLike(el) ? el.value.trim() : el.value;
  const own = el.dataset.error ? t(el.dataset.error) : null;

  if (v.badInput) return isWholeNumber(el) ? t("Enter a whole number.") : t("Enter a number.");
  if (v.valueMissing || (el.required && isTextLike(el) && value === "")) return own ?? t("This field is required.");
  if (value === "") return "";

  const minLength = Number(el.getAttribute("minlength") || 0);
  if (minLength && value.length < minLength) return own ?? t("Use at least {count} characters.", { count: minLength });

  if (el.type === "date" && (v.rangeUnderflow || v.rangeOverflow))
    return t("Pick a date between {min} and {max}.", { min: formatDate(el.min), max: formatDate(el.max) });
  if (v.rangeUnderflow || v.rangeOverflow) return own ?? t("Enter a number from {min} to {max}.", { min: el.min, max: el.max });
  if (v.stepMismatch) return isWholeNumber(el) ? t("Enter a whole number.") : t("Use at most 2 decimals.");

  const rule = RULES[el.dataset.rule];
  if (rule && !rule.test(value)) return t(rule.message);
  if (v.typeMismatch) return el.type === "email" ? t("Enter a valid email address.") : t(RULES.url.message);
  return "";
}

/** Shows (or clears) a field's error. Returns true when the field is valid. */
export function showFieldError(el, message = fieldError(el)) {
  const field = el.closest(".field");
  if (!field) return !message;
  field.classList.toggle("has-error", Boolean(message));
  const slot = field.querySelector(".field__error");
  if (slot && message) slot.textContent = message;
  el.setAttribute("aria-invalid", String(Boolean(message)));
  return !message;
}

/** Checks every field of a form. Focuses the first problem. Returns true when all are valid. */
export function validateForm(form) {
  let first = null;
  const seenRadios = new Set();
  for (const el of form.elements) {
    if (el.type === "radio") {
      if (seenRadios.has(el.name)) continue;
      seenRadios.add(el.name);
    }
    if (!showFieldError(el) && !first) first = el;
  }
  first?.focus();
  return !first;
}

// ---------------------------------------------------------------------------
// Live behaviour for every form on the page (also ones added later, like dialogs).

let enabled = false;

export function enableLiveValidation() {
  if (enabled) return;
  enabled = true;

  // Number fields: block characters a number can't contain (e, +, - and, for whole numbers, decimals).
  document.addEventListener("keydown", (event) => {
    const el = event.target;
    if (!(el instanceof HTMLInputElement) || el.type !== "number" || event.ctrlKey || event.metaKey) return;
    const blocked = ["e", "E", "+", "-"].concat(isWholeNumber(el) ? [".", ","] : []);
    if (blocked.includes(event.key)) {
      event.preventDefault();
      flash(el, isWholeNumber(el) ? t("Enter a whole number.") : t("Enter a number."));
    }
  });

  // Rule filters: drop characters that can never be valid (typing and pasting), keep the caret in place.
  document.addEventListener("input", (event) => {
    const el = event.target;
    if (!(el instanceof HTMLInputElement || el instanceof HTMLTextAreaElement)) return;
    const rule = RULES[el.dataset.rule];
    if (rule?.filter) {
      const before = el.value;
      const after = rule.filter(before);
      if (after !== before) {
        const caret = rule.filter(before.slice(0, el.selectionStart ?? before.length)).length;
        el.value = after;
        try {
          el.setSelectionRange(caret, caret);
        } catch {
          /* some input types don't support selection */
        }
        // Shorter means a character was refused (upper-casing a code isn't a mistake).
        if (after.length < before.length) flash(el, t(rule.message));
      }
    }
    updateCounter(el);
    // Once a field shows an error, re-check as you type so it clears as soon as it's fixed.
    if (el.closest(".field")?.classList.contains("has-error")) showFieldError(el);
  });

  // Check a field when you leave it (only if something was typed, so tabbing through doesn't nag).
  document.addEventListener("focusout", (event) => {
    const el = event.target;
    if (!(el instanceof HTMLInputElement || el instanceof HTMLTextAreaElement || el instanceof HTMLSelectElement)) return;
    if (!el.closest("form") || el.type === "radio" || el.type === "checkbox") return;
    if (el.value.trim() !== "" || el.closest(".field")?.classList.contains("has-error")) showFieldError(el);
  });

  // Character counters on long text fields.
  document.addEventListener("focusin", (event) => {
    if (event.target instanceof HTMLTextAreaElement) updateCounter(event.target);
  });
}

function updateCounter(el) {
  if (!(el instanceof HTMLTextAreaElement) || !el.maxLength || el.maxLength < 0) return;
  const field = el.closest(".field");
  if (!field) return;
  let counter = field.querySelector(".field__counter");
  if (!counter) {
    counter = document.createElement("span");
    counter.className = "field__counter";
    counter.setAttribute("aria-hidden", "true");
    field.append(counter);
  }
  counter.textContent = `${el.value.length}/${el.maxLength}`;
  counter.classList.toggle("is-near", el.value.length >= el.maxLength * 0.9);
}

/** Briefly shows why a key or character was refused, without marking the field as invalid. */
function flash(el, message) {
  const field = el.closest(".field");
  if (!field) return;
  let hint = field.querySelector(".field__flash");
  if (!hint) {
    hint = document.createElement("span");
    hint.className = "field__flash";
    hint.setAttribute("role", "status");
    field.append(hint);
  }
  hint.textContent = message;
  hint.classList.remove("is-visible");
  void hint.offsetWidth; // restart the fade
  hint.classList.add("is-visible");
  clearTimeout(hint.timer);
  hint.timer = setTimeout(() => hint.classList.remove("is-visible"), 2200);
}
