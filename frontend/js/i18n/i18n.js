/**
 * Translations.
 *
 * The English text is the key (like gettext): t("Book a table") returns "Reservar mesa" in Spanish
 * and the same English text when there's no translation. Static HTML is translated by walking the
 * page once at load; text built in JavaScript calls t(). Content from the API (menu items,
 * categories, error messages) arrives already translated, because every request sends
 * Accept-Language.
 *
 * Add a language: create js/i18n/<code>.js and add it to LANGUAGES. Run tools/i18n-check.mjs to see
 * what's missing.
 */
export const LANGUAGES = [
  { code: "en", name: "English", locale: "en-US" },
  { code: "es", name: "Español", locale: "es-MX" },
  { code: "pt", name: "Português", locale: "pt-BR" },
  { code: "fr", name: "Français", locale: "fr-FR" },
];

const STORAGE_KEY = "cafebee.lang";

function detect() {
  const saved = localStorage.getItem(STORAGE_KEY);
  if (LANGUAGES.some((l) => l.code === saved)) return saved;
  for (const preferred of navigator.languages ?? [navigator.language]) {
    const code = preferred?.slice(0, 2).toLowerCase();
    if (LANGUAGES.some((l) => l.code === code)) return code;
  }
  return "en";
}

export const lang = detect();
export const locale = LANGUAGES.find((l) => l.code === lang).locale;

const dictionary = lang === "en" ? {} : (await import(`./${lang}.js`)).default;

/** Strings that had no translation (for tools/i18n-check.mjs). */
const missing = new Set();
window.__i18nMissing = missing;

/** Translates a string. Placeholders like {count} are filled from vars. */
export function t(text, vars) {
  let result = dictionary[text];
  if (result === undefined) {
    if (lang !== "en") missing.add(text);
    result = text;
  }
  return vars ? result.replace(/\{(\w+)\}/g, (match, key) => (key in vars ? vars[key] : match)) : result;
}

export function setLanguage(code) {
  localStorage.setItem(STORAGE_KEY, code);
  location.reload();
}

// ---------------------------------------------------------------------------
// Static HTML

const ATTRIBUTES = ["placeholder", "aria-label", "title", "alt"];
const collapse = (s) => s.replace(/\s+/g, " ").trim();

/**
 * Translates the static text of a page (or part of one): text nodes, common attributes, and
 * elements marked data-i18n-html, whose inner HTML is translated as one piece
 * (for sentences with links or emphasis inside).
 */
export function translateDom(root = document) {
  if (lang === "en") return;

  root.querySelectorAll?.("[data-i18n-html]").forEach((el) => {
    const key = collapse(el.innerHTML);
    const translated = dictionary[key];
    if (translated) el.innerHTML = translated;
    else missing.add(key);
    el.dataset.i18nDone = "";
  });

  const walker = document.createTreeWalker(root.body ?? root, NodeFilter.SHOW_TEXT, {
    acceptNode(node) {
      const parent = node.parentElement;
      if (!parent || !/[A-Za-z]/.test(node.nodeValue)) return NodeFilter.FILTER_REJECT;
      if (parent.closest("script, style, code, .material-symbols-rounded, [data-i18n-skip], [data-i18n-done]"))
        return NodeFilter.FILTER_REJECT;
      return NodeFilter.FILTER_ACCEPT;
    },
  });
  for (let node = walker.nextNode(); node; node = walker.nextNode()) {
    const raw = node.nodeValue;
    const key = collapse(raw);
    const translated = dictionary[key];
    if (translated === undefined) {
      missing.add(key);
      continue;
    }
    // Keep the spaces around the text so inline elements still line up.
    node.nodeValue = raw.replace(raw.trim(), translated);
  }

  (root.querySelectorAll ? root : document).querySelectorAll(ATTRIBUTES.map((a) => `[${a}]`).join(",")).forEach((el) => {
    if (el.closest("[data-i18n-skip]")) return;
    for (const attr of ATTRIBUTES) {
      const value = el.getAttribute(attr);
      if (!value || !/[A-Za-z]/.test(value)) continue;
      el.setAttribute(attr, t(collapse(value)));
    }
  });
}

// Translate the page as soon as this module runs (before page scripts render anything).
document.documentElement.lang = lang;
if (lang !== "en") {
  document.title = t(document.title);
  const description = document.querySelector('meta[name="description"]');
  if (description) description.content = t(description.content);
  translateDom(document);
}
document.documentElement.classList.remove("i18n-pending");
