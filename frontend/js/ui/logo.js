/** The Cafebee mascot: a little bee sitting on a honeycomb cup. */
export const logoSvg = `
<svg class="brand__logo" viewBox="0 0 48 48" aria-hidden="true">
  <path d="M24 3 42 13.5v21L24 45 6 34.5v-21Z" fill="#ffcf70"/>
  <path d="M15 22h16v6a8 8 0 0 1-8 8 8 8 0 0 1-8-8z" fill="#5a3a2e"/>
  <path d="M31 24h2.5a3 3 0 0 1 0 6H31" fill="none" stroke="#5a3a2e" stroke-width="2.4"/>
  <path d="M19 18c0-2 2-2 2-4M24 18c0-2 2-2 2-4" fill="none" stroke="#fff8f1" stroke-width="2" stroke-linecap="round"/>
</svg>`;

export const beeSvg = `
<svg viewBox="0 0 64 64" aria-hidden="true">
  <ellipse class="wing" cx="27" cy="20" rx="9" ry="12" fill="#dcecf8" opacity=".9"/>
  <ellipse class="wing" cx="38" cy="20" rx="8" ry="11" fill="#eef6fc" opacity=".9"/>
  <defs><clipPath id="bee-body"><ellipse cx="30" cy="38" rx="17" ry="12"/></clipPath></defs>
  <ellipse cx="30" cy="38" rx="17" ry="12" fill="#ffcf70"/>
  <g clip-path="url(#bee-body)" fill="#3b2a22"><rect x="22" y="24" width="5" height="30"/><rect x="32" y="24" width="5" height="30"/></g>
  <circle cx="48" cy="36" r="8" fill="#3b2a22"/>
  <circle cx="51" cy="34" r="2" fill="#fff"/>
  <path d="M13 38l-6 1 6 2" fill="#3b2a22"/>
</svg>`;
