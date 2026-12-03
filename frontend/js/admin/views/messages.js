import { adminApi } from "../session.js";
import { escapeHtml, formatDateTime } from "../../core/format.js";
import { confirmDialog } from "../../ui/dialog.js";
import { toast } from "../../ui/toast.js";

let showOnlyUnread = true;

export const messagesView = {
  id: "messages",
  label: "Messages",
  icon: "mail",

  async render(container) {
    const messages = await adminApi.messages.list();
    const visible = showOnlyUnread ? messages.filter((m) => !m.isRead) : messages;
    const unread = messages.filter((m) => !m.isRead).length;

    container.innerHTML = `
      <div class="panel-toolbar">
        <div class="chip-row" role="toolbar" aria-label="Filter messages">
          <button class="chip" type="button" data-unread="true" aria-pressed="${showOnlyUnread}">Unread <span class="muted">${unread}</span></button>
          <button class="chip" type="button" data-unread="false" aria-pressed="${!showOnlyUnread}">All <span class="muted">${messages.length}</span></button>
        </div>
      </div>
      ${
        visible.length
          ? `<div class="message-list">${visible
              .map(
                (m, i) => `
            <article class="message ${m.isRead ? "" : "is-unread"}" data-id="${m.id}" style="--i:${i}">
              <div class="message__head">
                <div><div class="cell-title">${escapeHtml(m.subject)}</div><div class="cell-sub">${escapeHtml(m.name)} · ${escapeHtml(m.email)}</div></div>
                <span class="cell-sub">${formatDateTime(m.createdAt)}</span>
              </div>
              <p>${escapeHtml(m.message)}</p>
              <div class="order-card__actions">
                <a class="btn btn--sm btn--primary" href="mailto:${encodeURIComponent(m.email)}?subject=${encodeURIComponent("Re: " + m.subject)}">
                  <span class="material-symbols-rounded" aria-hidden="true">reply</span><span>Reply</span></a>
                <button class="btn btn--sm btn--tonal" type="button" data-action="read">
                  <span class="material-symbols-rounded" aria-hidden="true">${m.isRead ? "mark_email_unread" : "mark_email_read"}</span><span>${m.isRead ? "Mark unread" : "Mark read"}</span></button>
                <button class="btn btn--sm btn--text" type="button" data-action="delete" style="--btn-fg:var(--c-error)"><span class="material-symbols-rounded" aria-hidden="true">delete</span><span>Delete</span></button>
              </div>
            </article>`,
              )
              .join("")}</div>`
          : `<div class="empty-state"><span class="material-symbols-rounded" aria-hidden="true">inbox</span><h3>Inbox zero</h3><p>No ${showOnlyUnread ? "unread " : ""}messages.</p></div>`
      }`;

    const refresh = () => this.render(container);
    container.querySelector(".chip-row").addEventListener("click", (event) => {
      const chip = event.target.closest("[data-unread]");
      if (!chip) return;
      showOnlyUnread = chip.dataset.unread === "true";
      refresh();
    });

    container.querySelector(".message-list")?.addEventListener("click", async (event) => {
      const button = event.target.closest("[data-action]");
      if (!button) return;
      const message = messages.find((m) => m.id === Number(button.closest("[data-id]").dataset.id));
      if (button.dataset.action === "read") {
        await adminApi.messages.update(message.id, { isRead: !message.isRead });
      } else {
        const ok = await confirmDialog({ title: "Delete this message?", message: `From ${message.name}: "${message.subject}". This can't be undone.`, confirmLabel: "Delete", danger: true, icon: "delete" });
        if (!ok) return;
        await adminApi.messages.remove(message.id);
        toast("Message deleted", { icon: "delete" });
      }
      refresh();
    });
  },
};
