import { cart } from "../core/cart.js";
import { escapeHtml, formatMoney } from "../core/format.js";
import { describeStock } from "../core/stockFeed.js";
import { openItemDialog, refreshItemDialog } from "./itemDialog.js";
import { toast } from "./toast.js";
import { openCart } from "./cartSheet.js";
import { t } from "../i18n/i18n.js";

/** HTML for one menu item card. Every value from the API is escaped. */
export function renderMenuCard(item, index = 0) {
  const tags = [
    item.isFeatured ? `<span class="pill pill--honey"><span class="material-symbols-rounded icon-filled" aria-hidden="true">star</span>${t("Bestseller")}</span>` : "",
    item.isVegan ? `<span class="pill pill--mint"><span class="material-symbols-rounded" aria-hidden="true">eco</span>${t("Vegan")}</span>` : "",
  ].join("");

  return `
    <article class="menu-card enter${item.isAvailable ? "" : " is-sold-out"}" data-id="${item.id}" style="--i:${index}">
      <div class="menu-card__media">
        <img src="${escapeHtml(item.imageUrl)}" alt="${escapeHtml(item.name)}" loading="lazy" width="400" height="300">
        <div class="menu-card__tags">${tags}</div>
        ${item.isAvailable ? "" : `<span class="sold-out-label">${t("Sold out today")}</span>`}
      </div>
      <div class="menu-card__body">
        <h3 class="menu-card__title"><button type="button" data-action="details">${escapeHtml(item.name)}</button></h3>
        <p class="menu-card__desc">${escapeHtml(item.description)}</p>
        ${stockLine(item)}
        <div class="menu-card__footer">
          <span class="price">${formatMoney(item.price)}</span>
          <button class="icon-btn menu-card__add" type="button" data-action="add"
            aria-label="${t("Add {name} to your order", { name: escapeHtml(item.name) })}" ${item.isAvailable ? "" : "disabled"}>
            <span class="material-symbols-rounded" aria-hidden="true">add</span>
          </button>
        </div>
      </div>
    </article>`;
}

export function renderSkeletonCards(count = 6) {
  return Array.from(
    { length: count },
    () => `
    <div class="skeleton-card" aria-hidden="true">
      <div class="skeleton"></div>
      <div class="skeleton-card__lines">
        <div class="skeleton skeleton-line" style="width:60%"></div>
        <div class="skeleton skeleton-line"></div>
        <div class="skeleton skeleton-line" style="width:35%;height:22px"></div>
      </div>
    </div>`,
  ).join("");
}

/**
 * One click handler for a whole grid of cards (event delegation).
 * getItem(id) returns the menu item for a card.
 */
export function wireMenuCards(container, getItem) {
  container.addEventListener("click", (event) => {
    const card = event.target.closest(".menu-card");
    if (!card) return;
    const item = getItem(Number(card.dataset.id));
    if (!item) return;

    if (event.target.closest('[data-action="add"]')) {
      addToCart(item, 1, card.querySelector("img"));
    } else {
      openItemDialog(item);
    }
  });
}

export function addToCart(item, quantity, sourceImage) {
  if (!item.isAvailable) return;
  const room = cart.roomFor(item);
  if (room <= 0) {
    toast(
      item.stock === 1
        ? t("The last {name} is already in your order.", { name: item.name })
        : t("You already have all {count} {name} we have left.", { count: item.stock, name: item.name }),
      { type: "error" },
    );
    return;
  }
  const adding = Math.min(quantity, room);
  flyToCart(sourceImage, () => cart.add(item, adding));
  toast(adding < quantity ? t("Only {count} more {name} available, added {count}", { count: adding, name: item.name }) : t("{count} × {name} added", { count: adding, name: item.name }), {
    icon: "shopping_bag",
    action: { label: t("View order"), onClick: () => openCart() },
  });
}

/** The "12 in stock" / "Only 3 left" / "Sold out" line on a card. */
function stockLine(item) {
  const { tone, text } = describeStock(item);
  return `<p class="stock-line stock-line--${tone}" data-stock-line><span class="stock-dot" aria-hidden="true"></span><span>${text}</span></p>`;
}

/**
 * Applies live stock changes to the items and to every card showing them.
 * Returns the items whose stock actually changed.
 */
export function applyStockToCards(root, itemsById, changes) {
  const changedItems = [];
  for (const change of changes) {
    const item = itemsById.get(change.id);
    if (!item || (item.stock === change.stock && item.isAvailable === change.isAvailable)) continue;
    item.stock = change.stock;
    item.isAvailable = change.isAvailable;
    changedItems.push(item);
    root.querySelectorAll(`.menu-card[data-id="${item.id}"]`).forEach((card) => updateCardStock(card, item));
    refreshItemDialog(item);
  }
  return changedItems;
}

function updateCardStock(card, item) {
  card.classList.toggle("is-sold-out", !item.isAvailable);
  card.querySelector("[data-stock-line]").outerHTML = stockLine(item);
  const line = card.querySelector("[data-stock-line]");
  line.classList.add("stock-line--bump"); // replays the change animation

  const media = card.querySelector(".menu-card__media");
  let label = media.querySelector(".sold-out-label");
  if (!item.isAvailable && !label) {
    media.insertAdjacentHTML("beforeend", `<span class="sold-out-label sold-out-label--stamp">${t("Sold out today")}</span>`);
  } else if (item.isAvailable && label) {
    label.remove();
  }
  card.querySelector('[data-action="add"]').disabled = !item.isAvailable;
}

/** Animates a copy of the photo flying into the cart button, then runs done(). */
function flyToCart(image, done) {
  const target = [...document.querySelectorAll("[data-open-cart]")].find((el) => el.offsetParent !== null && !el.hidden);
  const reduce = matchMedia("(prefers-reduced-motion: reduce)").matches;
  if (!image || !target || reduce || !image.animate) {
    done();
    return;
  }

  const from = image.getBoundingClientRect();
  const to = target.getBoundingClientRect();
  const thumb = image.cloneNode();
  thumb.className = "fly-thumb";
  thumb.removeAttribute("loading");
  thumb.style.left = `${from.left + from.width / 2 - 32}px`;
  thumb.style.top = `${from.top + from.height / 2 - 32}px`;
  document.body.append(thumb);

  const dx = to.left + to.width / 2 - (from.left + from.width / 2);
  const dy = to.top + to.height / 2 - (from.top + from.height / 2);

  thumb
    .animate(
      [
        { transform: "translate(0, 0) scale(1.4)", opacity: 1 },
        { transform: `translate(${dx * 0.5}px, ${dy * 0.5 - 80}px) scale(0.9)`, opacity: 1, offset: 0.55 },
        { transform: `translate(${dx}px, ${dy}px) scale(0.2)`, opacity: 0.4 },
      ],
      { duration: 750, easing: "cubic-bezier(0.3, 0, 0, 1)" },
    )
    .finished.then(() => {
      thumb.remove();
      done();
    });
}
