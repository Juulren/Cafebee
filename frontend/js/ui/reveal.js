/**
 * Fades elements with class "reveal" in as they scroll into view.
 * Children of [data-reveal-stagger] get an increasing delay.
 */
const observer =
  "IntersectionObserver" in window
    ? new IntersectionObserver(
        (entries) => {
          for (const entry of entries) {
            if (entry.isIntersecting) {
              entry.target.classList.add("is-visible");
              observer.unobserve(entry.target);
            }
          }
        },
        { rootMargin: "0px 0px -8% 0px", threshold: 0.08 },
      )
    : null;

export function observeReveals(root = document) {
  root.querySelectorAll("[data-reveal-stagger]").forEach((group) => {
    [...group.children].forEach((child, index) => {
      child.classList.add("reveal");
      child.style.setProperty("--reveal-index", index);
    });
  });

  root.querySelectorAll(".reveal:not(.is-visible)").forEach((el) => {
    if (observer) observer.observe(el);
    else el.classList.add("is-visible");
  });
}

/** Animates a number from 0 to its data-count value when visible. */
export function animateCounters(root = document) {
  const counters = root.querySelectorAll("[data-count]");
  const reduce = matchMedia("(prefers-reduced-motion: reduce)").matches;

  const run = (el) => {
    const target = Number(el.dataset.count);
    const decimals = Number(el.dataset.decimals ?? 0);
    const suffix = el.dataset.suffix ?? "";
    if (reduce) {
      el.textContent = target.toFixed(decimals) + suffix;
      return;
    }
    const start = performance.now();
    const duration = 1400;
    const tick = (now) => {
      const p = Math.min(1, (now - start) / duration);
      const eased = 1 - Math.pow(1 - p, 3);
      el.textContent = (target * eased).toFixed(decimals) + suffix;
      if (p < 1) requestAnimationFrame(tick);
    };
    requestAnimationFrame(tick);
  };

  const io = new IntersectionObserver((entries) => {
    for (const entry of entries) {
      if (entry.isIntersecting) {
        run(entry.target);
        io.unobserve(entry.target);
      }
    }
  });
  counters.forEach((el) => io.observe(el));
}
