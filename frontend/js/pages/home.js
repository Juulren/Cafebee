import { CAFE, PHOTOS, photo } from "../config.js";
import { menuApi, reviewsApi } from "../core/api.js";
import { escapeHtml, initials, timeAgo, weekdayName } from "../core/format.js";
import { openStatus } from "../core/hours.js";
import { initLayout } from "../ui/layout.js";
import { renderMenuCard, renderSkeletonCards, wireMenuCards, applyStockToCards } from "../ui/menuCard.js";
import { onStockChange } from "../core/stockFeed.js";
import { animateCounters } from "../ui/reveal.js";
import { beeSvg } from "../ui/logo.js";
import { getCurrentWeather, drinkForWeather } from "../services/weather.js";
import { t } from "../i18n/i18n.js";

initLayout({ page: "index" });
fillPhotos();
showOpenStatus();
renderHours();
renderMap();
document.querySelector("[data-bee]").innerHTML = beeSvg;
document.querySelector("[data-address]").textContent = `${CAFE.address} · ${CAFE.phone}`;

loadFeatured();
loadReviews();
loadWeather();

function fillPhotos() {
  document.querySelectorAll("[data-photo]").forEach((img) => {
    const id = PHOTOS[img.dataset.photo];
    img.src = photo(id, img.dataset.photo === "hero" ? 900 : 700);
  });
}

function showOpenStatus() {
  const { isOpen, label } = openStatus();
  document.querySelector("[data-open-label]").textContent = label;
  document.querySelector("[data-open-dot]").classList.toggle("is-closed", !isOpen);
}

function renderHours() {
  const today = new Date().getDay();
  // Start the week on Monday
  const ordered = [...CAFE.hours.slice(1), CAFE.hours[0]];
  document.querySelector("[data-hours]").innerHTML = ordered
    .map(
      (h) => `<li class="${h.day === today ? "is-today" : ""}">
        <span>${weekdayName(h.day)}${h.day === today ? ` ${t("(today)")}` : ""}</span><span>${h.opens} – ${h.closes}</span></li>`,
    )
    .join("");
}

function renderMap() {
  const { latitude: lat, longitude: lon } = CAFE.location;
  const d = 0.006;
  const src = `https://www.openstreetmap.org/export/embed.html?bbox=${lon - d},${lat - d},${lon + d},${lat + d}&layer=mapnik&marker=${lat},${lon}`;
  document.querySelector("[data-map]").innerHTML =
    `<iframe title="${t("Map showing where Cafebee is")}" src="${src}" loading="lazy" referrerpolicy="no-referrer"></iframe>`;
}

async function loadFeatured() {
  const grid = document.querySelector("[data-featured]");
  grid.innerHTML = renderSkeletonCards(6);
  try {
    const items = await menuApi.list({ featured: true });
    const byId = new Map(items.map((i) => [i.id, i]));
    grid.innerHTML = items.map(renderMenuCard).join("");
    wireMenuCards(grid, (id) => byId.get(id));
    onStockChange((changes) => applyStockToCards(grid, byId, changes));
  } catch (error) {
    grid.innerHTML = errorState(error);
  }
}

async function loadReviews() {
  const host = document.querySelector("[data-reviews]");
  try {
    const [reviews, summary] = await Promise.all([reviewsApi.listApproved(), reviewsApi.summary()]);

    host.innerHTML = reviews
      .map(
        (r) => `
        <article class="review">
          <div class="star-display" aria-label="${t("{rating} out of 5 stars", { rating: r.rating })}">${stars(r.rating)}</div>
          <blockquote>“${escapeHtml(r.comment)}”</blockquote>
          <footer><span class="avatar" aria-hidden="true">${escapeHtml(initials(r.authorName))}</span>
            <span>${escapeHtml(r.authorName)}<br><small class="muted">${timeAgo(r.createdAt)}</small></span></footer>
        </article>`,
      )
      .join("");

    document.querySelector("[data-summary]").innerHTML = `
      <strong>${summary.averageRating.toFixed(1)}</strong>
      <span class="star-display">${stars(Math.round(summary.averageRating))}</span>
      <span class="muted">${t("{count} reviews", { count: summary.totalReviews })}</span>`;
    document.querySelector("[data-rating-value]").textContent = `${summary.averageRating.toFixed(1)} / 5`;
    document.querySelector("[data-rating-count]").textContent = t("from {count} reviews", { count: summary.totalReviews });
    document.querySelector("[data-rating-counter]").dataset.count = summary.averageRating;
  } catch (error) {
    host.innerHTML = errorState(error);
  } finally {
    animateCounters();
  }

  document.querySelectorAll("[data-scroll]").forEach((button) =>
    button.addEventListener("click", () => {
      host.scrollBy({ left: Number(button.dataset.scroll) * host.clientWidth * 0.8, behavior: "smooth" });
    }),
  );
}

async function loadWeather() {
  const box = document.querySelector("[data-weather]");
  try {
    const weather = await getCurrentWeather(CAFE.location);
    const tip = drinkForWeather(weather.temperature, weather.rainy);
    // The API searches the original (English) names and answers with the translated item.
    const [drink] = await menuApi.list({ search: tip.name }).catch(() => []);
    const link = drink
      ? `<a href="menu.html?item=${drink.id}">${escapeHtml(drink.name)}</a>`
      : `<a href="menu.html">${escapeHtml(tip.name)}</a>`;
    box.innerHTML = `
      <span class="material-symbols-rounded weather__icon" aria-hidden="true">${weather.icon}</span>
      <div>
        <div class="weather__temp">${weather.temperature}°C</div>
        <div>${t("{weather} in {city}.", { weather: weather.label, city: t("Mexico City") })} ${tip.reason} ${link}.</div>
      </div>`;

    const chip = document.querySelector("[data-weather-chip]");
    chip.querySelector("[data-weather-icon]").textContent = weather.icon;
    chip.querySelector("[data-weather-temp]").textContent = `${weather.temperature}°C`;
    chip.querySelector("[data-weather-label]").textContent = t("{weather} today", { weather: weather.label });
    chip.hidden = false;
  } catch {
    box.innerHTML = `<span class="material-symbols-rounded weather__icon" aria-hidden="true">coffee</span>
      <div>${t("Whatever the weather, there's a coffee for it.")}</div>`;
  }
}

function stars(rating) {
  return Array.from(
    { length: 5 },
    (_, i) => `<span class="material-symbols-rounded ${i < rating ? "icon-filled" : ""}" aria-hidden="true">star</span>`,
  ).join("");
}

function errorState(error) {
  return `<div class="empty-state" style="grid-column:1/-1">
    <span class="material-symbols-rounded" aria-hidden="true">cloud_off</span>
    <h3>${t("We couldn't load this")}</h3><p>${escapeHtml(error.message)}</p></div>`;
}
