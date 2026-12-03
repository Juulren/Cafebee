import { escapeHtml } from "../core/format.js";
import { t } from "../i18n/i18n.js";

/** Opens a native <dialog> with the enter animation. Closes on backdrop click. */
export function openDialog(dialog) {
  if (!dialog.dataset.wired) {
    dialog.dataset.wired = "true";
    dialog.addEventListener("click", (event) => {
      if (event.target === dialog) closeDialog(dialog); // click on the backdrop
    });
    dialog.addEventListener("cancel", (event) => {
      event.preventDefault(); // Esc: animate out instead of closing instantly
      closeDialog(dialog);
    });
    dialog.querySelectorAll("[data-close-dialog]").forEach((btn) =>
      btn.addEventListener("click", () => closeDialog(dialog)),
    );
  }
  dialog.showModal();
}

/** Plays the exit animation, then closes. */
export function closeDialog(dialog, returnValue) {
  if (!dialog.open) return;
  const reduceMotion = matchMedia("(prefers-reduced-motion: reduce)").matches;
  if (reduceMotion) {
    dialog.close(returnValue);
    return;
  }
  dialog.classList.add("is-closing");
  dialog.addEventListener(
    "animationend",
    () => {
      dialog.classList.remove("is-closing");
      dialog.close(returnValue);
    },
    { once: true },
  );
}

/** Material confirm dialog. Resolves true/false. */
export function confirmDialog({ title, message, confirmLabel = t("Confirm"), danger = false, icon = "help" }) {
  return new Promise((resolve) => {
    const dialog = document.createElement("dialog");
    dialog.className = "dialog";
    dialog.style.width = "min(100% - 32px, 420px)";
    dialog.innerHTML = `
      <div class="dialog__header">
        <div>
          <span class="material-symbols-rounded" style="font-size:32px;color:${danger ? "var(--c-error)" : "var(--c-primary)"}">${icon}</span>
          <h2 style="font-size:var(--fs-xl);margin:var(--space-3) 0 0">${escapeHtml(title)}</h2>
        </div>
      </div>
      <div class="dialog__body"><p class="muted" style="margin:0">${escapeHtml(message)}</p></div>
      <div class="dialog__actions">
        <button class="btn btn--text" type="button" data-answer="no">${t("Cancel")}</button>
        <button class="btn ${danger ? "btn--danger" : "btn--primary"}" type="button" data-answer="yes">${escapeHtml(confirmLabel)}</button>
      </div>`;
    document.body.append(dialog);

    dialog.addEventListener("click", (event) => {
      const answer = event.target.closest("[data-answer]")?.dataset.answer;
      if (answer) closeDialog(dialog, answer);
    });
    dialog.addEventListener("close", () => {
      resolve(dialog.returnValue === "yes");
      dialog.remove();
    });
    openDialog(dialog);
    dialog.querySelector('[data-answer="yes"]').focus();
  });
}
