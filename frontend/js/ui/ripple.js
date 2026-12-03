/** Material ripple on any element matching the selector (event delegation, works for new elements too). */
export function enableRipples(selector = ".btn, .icon-btn, .chip, .fab, .tab") {
  document.addEventListener("pointerdown", (event) => {
    const host = event.target.closest(selector);
    if (!host || host.disabled) return;

    host.classList.add("ripple-host");
    const rect = host.getBoundingClientRect();
    const size = Math.max(rect.width, rect.height) * 2;
    const ripple = document.createElement("span");
    ripple.className = "ripple";
    ripple.style.width = ripple.style.height = `${size}px`;
    ripple.style.left = `${event.clientX - rect.left - size / 2}px`;
    ripple.style.top = `${event.clientY - rect.top - size / 2}px`;
    host.append(ripple);
    ripple.addEventListener("animationend", () => ripple.remove());
  });
}
