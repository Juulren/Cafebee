import { LANGUAGES, lang, setLanguage, t } from "../i18n/i18n.js";

/**
 * Turns a button into a language picker: a small menu listing every language.
 * placement: "below" (header), "side" (dashboard rail) or "above" (bottom bar on phones).
 */
export function wireLanguageMenu(button, { placement = "below" } = {}) {
  const current = LANGUAGES.find((l) => l.code === lang);
  button.setAttribute("aria-haspopup", "menu");
  button.setAttribute("aria-expanded", "false");
  button.setAttribute("aria-label", t("Language: {name}", { name: current.name }));
  button.title = button.getAttribute("aria-label");
  const code = button.querySelector("[data-lang-code]");
  if (code) code.textContent = current.code.toUpperCase();

  const menu = document.createElement("div");
  menu.className = `lang-menu lang-menu--${placement}`;
  menu.setAttribute("role", "menu");
  menu.hidden = true;
  menu.innerHTML = LANGUAGES.map(
    (l) => `<button type="button" role="menuitemradio" aria-checked="${l.code === lang}" data-lang="${l.code}" lang="${l.code}">
      <span class="lang-menu__code">${l.code.toUpperCase()}</span><span>${l.name}</span>
      ${l.code === lang ? `<span class="material-symbols-rounded" aria-hidden="true">check</span>` : ""}
    </button>`,
  ).join("");
  document.body.append(menu);

  const close = () => {
    menu.hidden = true;
    button.setAttribute("aria-expanded", "false");
    document.removeEventListener("pointerdown", onOutside, true);
    document.removeEventListener("keydown", onKey);
  };
  const onOutside = (event) => {
    if (!menu.contains(event.target) && !button.contains(event.target)) close();
  };
  const onKey = (event) => {
    if (event.key === "Escape") {
      close();
      button.focus();
    }
    if (event.key === "ArrowDown" || event.key === "ArrowUp") {
      event.preventDefault();
      const items = [...menu.querySelectorAll("button")];
      const i = items.indexOf(document.activeElement);
      items[(i + (event.key === "ArrowDown" ? 1 : items.length - 1)) % items.length].focus();
    }
  };

  button.addEventListener("click", () => {
    if (!menu.hidden) return close();
    const rect = button.getBoundingClientRect();
    menu.hidden = false;
    if (placement === "side") {
      menu.style.left = `${rect.right + 8}px`;
      menu.style.top = `${Math.min(rect.top, innerHeight - menu.offsetHeight - 8)}px`;
    } else if (placement === "above") {
      menu.style.top = `${rect.top - menu.offsetHeight - 8}px`;
      menu.style.left = `${Math.max(8, Math.min(rect.left, innerWidth - menu.offsetWidth - 8))}px`;
    } else {
      menu.style.top = `${rect.bottom + 8}px`;
      menu.style.left = `${Math.max(8, Math.min(rect.right - menu.offsetWidth, innerWidth - menu.offsetWidth - 8))}px`;
    }
    button.setAttribute("aria-expanded", "true");
    menu.querySelector('[aria-checked="true"]').focus();
    document.addEventListener("pointerdown", onOutside, true);
    document.addEventListener("keydown", onKey);
  });

  menu.addEventListener("click", (event) => {
    const choice = event.target.closest("[data-lang]");
    if (!choice) return;
    close();
    if (choice.dataset.lang !== lang) setLanguage(choice.dataset.lang);
  });
}
