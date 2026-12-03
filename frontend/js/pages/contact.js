import { CAFE } from "../config.js";
import { contactApi, reviewsApi } from "../core/api.js";
import { initLayout } from "../ui/layout.js";
import { readForm, showErrors, validateLocally, withLoading, clearErrors } from "../ui/forms.js";
import { toast } from "../ui/toast.js";
import { observeReveals } from "../ui/reveal.js";

renderTiles();
renderStars();
initLayout({ page: "contact" });

function renderTiles() {
  const mapUrl = `https://www.openstreetmap.org/?mlat=${CAFE.location.latitude}&mlon=${CAFE.location.longitude}#map=17/${CAFE.location.latitude}/${CAFE.location.longitude}`;
  const tiles = [
    { href: CAFE.phoneHref, icon: "call", title: "Call us", text: CAFE.phone, bg: "--c-mint", fg: "--c-on-mint" },
    { href: `mailto:${CAFE.email}`, icon: "mail", title: "Email", text: CAFE.email, bg: "--c-lavender", fg: "--c-on-lavender" },
    { href: mapUrl, icon: "location_on", title: "Visit", text: CAFE.address, bg: "--c-peach", fg: "--c-on-peach", external: true },
    { href: CAFE.socials.instagram, icon: "photo_camera", title: "Instagram", text: "@cafebee", bg: "--c-blush", fg: "--c-on-blush", external: true },
  ];
  document.querySelector("[data-contact-tiles]").innerHTML = tiles
    .map(
      (t) => `
      <a class="contact-tile" href="${t.href}" style="background:var(${t.bg});color:var(${t.fg})" ${t.external ? 'target="_blank" rel="noopener"' : ""}>
        <span class="material-symbols-rounded" aria-hidden="true">${t.icon}</span>
        <span><strong>${t.title}</strong>${t.text}</span>
      </a>`,
    )
    .join("");
}

function renderStars() {
  // Rendered 5 → 1 because the CSS uses row-reverse to highlight "this star and the ones before it".
  document.querySelector("[data-stars]").innerHTML = [5, 4, 3, 2, 1]
    .map(
      (n) => `<input type="radio" id="star-${n}" name="rating" value="${n}" required data-error="Choose 1 to 5 stars." aria-label="${n} star${n > 1 ? "s" : ""}">
        <label for="star-${n}" class="material-symbols-rounded icon-filled" title="${n} star${n > 1 ? "s" : ""}" aria-hidden="true">star</label>`,
    )
    .join("");
}

// --- Contact form ---
const contactForm = document.querySelector("[data-contact-form]");
contactForm.addEventListener("submit", (event) => {
  event.preventDefault();
  if (!validateLocally(contactForm)) return;
  withLoading(contactForm.querySelector("[type=submit]"), async () => {
    try {
      const data = readForm(contactForm);
      await contactApi.send(data);
      showThanks(contactForm, "Message sent!", `Thanks, ${data.name.split(" ")[0]}. We'll write back to ${data.email} within a day.`, "mark_email_read");
    } catch (error) {
      showErrors(contactForm, error);
    }
  });
});

// --- Review form ---
const reviewForm = document.querySelector("[data-review-form]");
reviewForm.addEventListener("submit", (event) => {
  event.preventDefault();
  if (!validateLocally(reviewForm)) return;
  withLoading(reviewForm.querySelector("[type=submit]"), async () => {
    try {
      const data = readForm(reviewForm);
      await reviewsApi.submit({ authorName: data.authorName, rating: Number(data.rating), comment: data.comment });
      showThanks(reviewForm, "Thank you for your review!", "It will appear on our home page once our team has had a look.", "favorite");
    } catch (error) {
      showErrors(reviewForm, error);
    }
  });
});

/** Swaps a form for a thank-you message, with a button to show the form again. */
function showThanks(form, title, message, icon) {
  const box = document.createElement("div");
  box.className = "success-box checkout-step";
  box.innerHTML = `
    <span class="check material-symbols-rounded" aria-hidden="true">${icon}</span>
    <h3 style="margin:0"></h3><p class="muted" style="margin:0"></p>
    <button class="btn btn--tonal" type="button">Send another</button>`;
  box.querySelector("h3").textContent = title;
  box.querySelector("p").textContent = message;
  form.hidden = true;
  form.after(box);
  toast(title, { icon });

  box.querySelector("button").addEventListener("click", () => {
    form.reset();
    clearErrors(form);
    box.remove();
    form.hidden = false;
  });
}

observeReveals();
