import { t } from "../i18n/i18n.js";

/**
 * Light / dark theme.
 * The inline script in each page's <head> sets data-theme before the page is drawn (no flash).
 * This module adds the toggle buttons, remembers the choice, and follows the device setting
 * until the visitor picks one.
 */
const STORAGE_KEY = "cafebee.theme";
const systemDark = matchMedia("(prefers-color-scheme: dark)");

export const currentTheme = () => document.documentElement.dataset.theme === "dark" ? "dark" : "light";

/** Turns a button into a theme toggle. Works with any number of buttons on the page. */
export function wireThemeToggle(button) {
  const sync = () => {
    const dark = currentTheme() === "dark";
    button.querySelector(".material-symbols-rounded").textContent = dark ? "light_mode" : "dark_mode";
    button.setAttribute("aria-label", dark ? t("Switch to light mode") : t("Switch to dark mode"));
    button.title = button.getAttribute("aria-label");
    button.setAttribute("aria-pressed", String(dark));
  };
  button.addEventListener("click", (event) => {
    const next = currentTheme() === "dark" ? "light" : "dark";
    localStorage.setItem(STORAGE_KEY, next);
    setTheme(next, event);
  });
  document.addEventListener("theme:change", sync);
  sync();
}

/** Applies a theme, with a circular reveal from the click point when the browser supports it. */
export function setTheme(theme, event) {
  const apply = () => {
    document.documentElement.dataset.theme = theme;
    document.querySelector('meta[name="theme-color"]')?.setAttribute("content", theme === "dark" ? "#17110e" : "#fff8f1");
    document.dispatchEvent(new Event("theme:change"));
  };

  const reduceMotion = matchMedia("(prefers-reduced-motion: reduce)").matches;
  if (!document.startViewTransition || reduceMotion || !event) {
    apply();
    return;
  }

  const x = event.clientX ?? innerWidth / 2;
  const y = event.clientY ?? 0;
  const radius = Math.hypot(Math.max(x, innerWidth - x), Math.max(y, innerHeight - y));
  document.documentElement.classList.add("theme-switching");
  const transition = document.startViewTransition(apply);
  transition.ready
    .then(() =>
      document.documentElement.animate(
        { clipPath: [`circle(0 at ${x}px ${y}px)`, `circle(${radius}px at ${x}px ${y}px)`] },
        { duration: 550, easing: "cubic-bezier(0.3, 0, 0, 1)", pseudoElement: "::view-transition-new(root)" },
      ),
    )
    .catch(() => {});
  transition.finished.finally(() => document.documentElement.classList.remove("theme-switching")).catch(() => {});
}

// Follow the device setting until the visitor chooses.
systemDark.addEventListener("change", (e) => {
  if (!localStorage.getItem(STORAGE_KEY)) setTheme(e.matches ? "dark" : "light");
});
