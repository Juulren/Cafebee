import { t } from "../i18n/i18n.js";

/**
 * Side sheet (drawer) with scrim, focus handling and Esc to close.
 * Returns { element, body, footer, open(trigger), close() }.
 */
export function createSheet({ side = "right", title, label, body = "", footer = "", onToggle }) {
  const sheet = document.createElement("div");
  sheet.className = `sheet${side === "left" ? " sheet--left" : ""}`;
  sheet.innerHTML = `
    <div class="sheet__scrim" data-close></div>
    <section class="sheet__panel" role="dialog" aria-modal="true" aria-label="${label}" tabindex="-1">
      <header class="sheet__header">
        <h2 style="display:flex;align-items:center;gap:8px">${title}</h2>
        <button class="icon-btn" type="button" data-close aria-label="${t("Close")}">
          <span class="material-symbols-rounded" aria-hidden="true">close</span>
        </button>
      </header>
      <div class="sheet__body">${body}</div>
      ${footer ? `<footer class="sheet__footer">${footer}</footer>` : ""}
    </section>`;
  document.body.append(sheet);

  const panel = sheet.querySelector(".sheet__panel");
  let lastTrigger = null;

  const onKey = (event) => {
    if (event.key === "Escape") close();
    if (event.key === "Tab") trapFocus(event, panel);
  };

  function open(trigger) {
    lastTrigger = trigger ?? document.activeElement;
    sheet.classList.add("is-open");
    document.documentElement.style.overflow = "hidden";
    document.addEventListener("keydown", onKey);
    setTimeout(() => panel.focus(), 50);
    onToggle?.(true);
  }

  function close() {
    sheet.classList.remove("is-open");
    document.documentElement.style.overflow = "";
    document.removeEventListener("keydown", onKey);
    lastTrigger?.focus?.();
    onToggle?.(false);
  }

  sheet.addEventListener("click", (event) => {
    if (event.target.closest("[data-close]")) close();
  });

  return {
    element: sheet,
    body: sheet.querySelector(".sheet__body"),
    footer: sheet.querySelector(".sheet__footer"),
    open,
    close,
    get isOpen() {
      return sheet.classList.contains("is-open");
    },
  };
}

function trapFocus(event, container) {
  const focusable = [...container.querySelectorAll("a[href], button:not([disabled]), input, select, textarea")].filter(
    (el) => el.offsetParent !== null,
  );
  if (!focusable.length) return;
  const first = focusable[0];
  const last = focusable.at(-1);
  if (event.shiftKey && document.activeElement === first) {
    event.preventDefault();
    last.focus();
  } else if (!event.shiftKey && document.activeElement === last) {
    event.preventDefault();
    first.focus();
  }
}
