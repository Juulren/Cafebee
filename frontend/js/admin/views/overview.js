import { adminApi } from "../session.js";
import { escapeHtml, formatMoney } from "../../core/format.js";
import { restockItem } from "./menu.js";
import { t } from "../../i18n/i18n.js";

export const overviewView = {
  id: "overview",
  label: t("Overview"),
  icon: "space_dashboard",

  async render(container) {
    const stats = await adminApi.stats();
    const cards = [
      { label: t("Orders today"), value: stats.ordersToday, icon: "receipt_long", bg: "--c-honey-soft", fg: "--c-on-honey", link: "orders" },
      { label: t("Revenue today"), value: formatMoney(stats.revenueToday), icon: "payments", bg: "--c-mint", fg: "--c-on-mint", link: "orders" },
      { label: t("Orders in progress"), value: stats.activeOrders, icon: "coffee_maker", bg: "--c-lavender", fg: "--c-on-lavender", link: "orders" },
      { label: t("Bookings today"), value: stats.reservationsToday, icon: "event_seat", bg: "--c-sky", fg: "--c-on-sky", link: "reservations" },
      { label: t("Bookings to confirm"), value: stats.pendingReservations, icon: "pending_actions", bg: "--c-peach", fg: "--c-on-peach", link: "reservations" },
      { label: t("Reviews to approve"), value: stats.pendingReviews, icon: "rate_review", bg: "--c-blush", fg: "--c-on-blush", link: "reviews" },
      { label: t("Unread messages"), value: stats.unreadMessages, icon: "mark_email_unread", bg: "--c-butter", fg: "--c-on-honey", link: "messages" },
      { label: t("Sold out items"), value: `${stats.soldOutItems} / ${stats.menuItems}`, icon: "remove_shopping_cart", bg: "--c-surface-high", fg: "--c-text", link: "menu" },
    ];
    const max = Math.max(1, ...stats.topItems.map((top) => top.quantity));

    container.innerHTML = `
      <div class="stat-grid">
        ${cards
          .map(
            (c, i) => `
          <a class="stat-card" href="#${c.link}" style="--i:${i};background:var(${c.bg});color:var(${c.fg});text-decoration:none">
            <span class="material-symbols-rounded" aria-hidden="true">${c.icon}</span>
            <strong>${c.value}</strong><span>${c.label}</span>
          </a>`,
          )
          .join("")}
      </div>
      <div class="overview-grid">
        <section class="card card--pad">
          <h2 style="font-size:var(--fs-xl)">${t("Best sellers")}</h2>
          ${
            stats.topItems.length
              ? `<ol class="bar-list">${stats.topItems
                  .map(
                    (top) => `<li><div class="bar-list__row"><span>${escapeHtml(top.name)}</span><span>${t("{count} sold", { count: top.quantity })}</span></div>
                    <div class="bar-list__track"><div class="bar-list__fill" style="width:${(top.quantity / max) * 100}%"></div></div></li>`,
                  )
                  .join("")}</ol>`
              : `<p class="muted">${t("No orders yet.")}</p>`
          }
        </section>
        <section class="card card--pad">
          <h2 style="font-size:var(--fs-xl)">${t("Running low")}</h2>
          ${
            stats.lowStock.length
              ? `<ul class="low-stock-list">${stats.lowStock
                  .map(
                    (s) => `<li>
                      <span>${escapeHtml(s.name)}</span>
                      <span class="pill ${s.stock === 0 ? "pill--error" : "pill--peach"}">${s.stock === 0 ? t("Sold out") : t("{count} left", { count: s.stock })}</span>
                      <button class="btn btn--sm btn--tonal" type="button" data-restock="${s.id}" data-name="${escapeHtml(s.name)}" data-stock="${s.stock}">${t("Restock")}</button>
                    </li>`,
                  )
                  .join("")}</ul>`
              : `<p class="muted">${t("Everything is well stocked.")}</p>`
          }
        </section>
        <section class="card card--pad">
          <h2 style="font-size:var(--fs-xl)">${t("Guest rating")}</h2>
          <p style="display:flex;align-items:baseline;gap:8px;margin:0">
            <strong style="font-family:var(--font-display);font-size:var(--fs-hero);line-height:1">${stats.averageRating.toFixed(1)}</strong>
            <span class="muted">/ 5 from approved reviews</span>
          </p>
          <div style="display:flex;flex-wrap:wrap;gap:var(--space-2);margin-top:var(--space-5)">
            <a class="btn btn--tonal btn--sm" href="#reviews">${t("Moderate reviews")}</a>
            <a class="btn btn--tonal btn--sm" href="#menu">${t("Update the menu")}</a>
            <a class="btn btn--tonal btn--sm" href="index.html" target="_blank">${t("Open the website")}</a>
          </div>
        </section>
      </div>`;

    container.querySelectorAll("[data-restock]").forEach((button) =>
      button.addEventListener("click", () =>
        restockItem(
          { id: Number(button.dataset.restock), name: button.dataset.name, stock: Number(button.dataset.stock) },
          () => this.render(container),
        ),
      ),
    );
  },
};
