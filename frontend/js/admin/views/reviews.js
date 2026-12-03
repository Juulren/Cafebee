import { adminApi } from "../session.js";
import { escapeHtml, timeAgo } from "../../core/format.js";
import { openFormDialog } from "../formDialog.js";
import { confirmDialog } from "../../ui/dialog.js";
import { toast } from "../../ui/toast.js";
import { t } from "../../i18n/i18n.js";

const FILTERS = [
  { id: "waiting", label: t("Waiting"), match: (r) => !r.isApproved },
  { id: "approved", label: t("Published"), match: (r) => r.isApproved },
  { id: "all", label: t("All"), match: () => true },
];
let filter = "waiting";

const stars = (n) =>
  Array.from({ length: 5 }, (_, i) => `<span class="material-symbols-rounded ${i < n ? "icon-filled" : ""}" aria-hidden="true">star</span>`).join("");

export const reviewsView = {
  id: "reviews",
  label: t("Reviews"),
  icon: "reviews",

  async render(container) {
    const reviews = await adminApi.reviews.list();
    const visible = reviews.filter(FILTERS.find((f) => f.id === filter).match);

    container.innerHTML = `
      <div class="panel-toolbar">
        <div class="chip-row" role="toolbar" aria-label="${t("Filter reviews")}">
          ${FILTERS.map((f) => `<button class="chip" type="button" data-filter="${f.id}" aria-pressed="${f.id === filter}">${f.label} <span class="muted">${reviews.filter(f.match).length}</span></button>`).join("")}
        </div>
      </div>
      ${
        visible.length
          ? `<div class="message-list">${visible
              .map(
                (r, i) => `
            <article class="message ${r.isApproved ? "" : "is-unread"}" data-id="${r.id}" style="--i:${i}">
              <div class="message__head">
                <div><span class="cell-title">${escapeHtml(r.authorName)}</span> <span class="star-display" aria-label="${t("{rating} out of 5 stars", { rating: r.rating })}">${stars(r.rating)}</span></div>
                <span class="cell-sub">${timeAgo(r.createdAt)} · ${r.isApproved ? `<span class="pill pill--mint">${t("Published")}</span>` : `<span class="pill pill--honey">${t("Waiting")}</span>`}</span>
              </div>
              <p>${escapeHtml(r.comment)}</p>
              <div class="order-card__actions">
                <button class="btn btn--sm ${r.isApproved ? "btn--tonal" : "btn--primary"}" type="button" data-action="toggle">
                  <span class="material-symbols-rounded" aria-hidden="true">${r.isApproved ? "visibility_off" : "check"}</span><span>${r.isApproved ? "Hide" : "Approve"}</span></button>
                <button class="btn btn--sm btn--text" type="button" data-action="edit"><span class="material-symbols-rounded" aria-hidden="true">edit</span><span>${t("Edit")}</span></button>
                <button class="btn btn--sm btn--text" type="button" data-action="delete" style="--btn-fg:var(--c-error)"><span class="material-symbols-rounded" aria-hidden="true">delete</span><span>${t("Delete")}</span></button>
              </div>
            </article>`,
              )
              .join("")}</div>`
          : `<div class="empty-state"><span class="material-symbols-rounded" aria-hidden="true">reviews</span><h3>${t("Nothing to review")}</h3><p>${t("New reviews from the website wait here for approval.")}</p></div>`
      }`;

    const refresh = () => this.render(container);
    container.querySelector(".chip-row").addEventListener("click", (event) => {
      const chip = event.target.closest("[data-filter]");
      if (!chip) return;
      filter = chip.dataset.filter;
      refresh();
    });

    container.querySelector(".message-list")?.addEventListener("click", async (event) => {
      const button = event.target.closest("[data-action]");
      if (!button) return;
      const review = reviews.find((r) => r.id === Number(button.closest("[data-id]").dataset.id));
      const body = { authorName: review.authorName, rating: review.rating, comment: review.comment, isApproved: review.isApproved };

      if (button.dataset.action === "toggle") {
        await adminApi.reviews.update(review.id, { ...body, isApproved: !review.isApproved });
        toast(review.isApproved ? "Review hidden from the website" : "Review published", { icon: "reviews" });
      } else if (button.dataset.action === "edit") {
        const saved = await openFormDialog({
          title: t("Edit review"),
          icon: "rate_review",
          fields: [
            { name: "authorName", label: "Name", required: true, minLength: 2, maxLength: 80, rule: "name" },
            { name: "rating", label: "Rating", type: "select", numeric: true, translateOptions: false, options: [5, 4, 3, 2, 1].map((n) => ({ value: n, label: n === 1 ? t("1 star") : t("{count} stars", { count: n }) })) },
            { name: "comment", label: "Comment", type: "textarea", required: true, minLength: 10, maxLength: 500 },
            { name: "flags", type: "switches", options: [{ name: "isApproved", label: "Published on the website" }] },
          ],
          values: body,
          onSubmit: (v) => adminApi.reviews.update(review.id, v),
        });
        if (!saved) return;
        toast(t("Review updated"), { icon: "reviews" });
      } else if (button.dataset.action === "delete") {
        const ok = await confirmDialog({ title: t("Delete this review?"), message: t("This can't be undone."), confirmLabel: t("Delete"), danger: true, icon: "delete" });
        if (!ok) return;
        await adminApi.reviews.remove(review.id);
        toast(t("Review deleted"), { icon: "delete" });
      }
      refresh();
    });
  },
};
