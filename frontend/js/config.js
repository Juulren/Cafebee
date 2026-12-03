/**
 * Site-wide settings. Change the café details here.
 */

// Normally the API serves the website, so calls go to the same origin (works on any port).
// When the site is opened with VS Code Live Server (:5500), calls go to the API on :5080.
const LIVE_SERVER_PORTS = ["5500"];
const API_DEV_URL = "http://localhost:5080";

export const API_BASE_URL = LIVE_SERVER_PORTS.includes(location.port) ? API_DEV_URL : "";

export const CAFE = {
  name: "Cafebee",
  tagline: "Specialty coffee & bakery",
  address: "Av. Álvaro Obregón 120, Roma Norte, Mexico City",
  phone: "+52 55 0123 4567",
  phoneHref: "tel:+525501234567",
  email: "hola@cafebee.example",
  // Used for the live weather (Open-Meteo) and the map (OpenStreetMap)
  location: { latitude: 19.4194, longitude: -99.1617, city: "Mexico City" },
  currency: "USD",
  locale: "en-US",
  // 0 = Sunday ... 6 = Saturday. Must match the "Cafe" section of appsettings.json.
  hours: [
    { day: 0, label: "Sunday", opens: "08:00", closes: "20:00" },
    { day: 1, label: "Monday", opens: "08:00", closes: "20:00" },
    { day: 2, label: "Tuesday", opens: "08:00", closes: "20:00" },
    { day: 3, label: "Wednesday", opens: "08:00", closes: "20:00" },
    { day: 4, label: "Thursday", opens: "08:00", closes: "20:00" },
    { day: 5, label: "Friday", opens: "08:00", closes: "20:00" },
    { day: 6, label: "Saturday", opens: "08:00", closes: "20:00" },
  ],
  reservations: { firstSlot: "08:00", lastSlot: "19:00", stepMinutes: 30, maxPartySize: 12 },
  socials: {
    instagram: "https://instagram.com/",
    facebook: "https://facebook.com/",
    tiktok: "https://tiktok.com/",
  },
};

/** Free stock photos (Unsplash license) used around the site. */
export const photo = (id, width = 1200) =>
  `https://images.unsplash.com/photo-${id}?auto=format&fit=crop&w=${width}&q=80`;

export const PHOTOS = {
  hero: "1509042239860-f550ce710b93",
  interior: "1554118811-1e0d58224f24",
  window: "1445116572660-236099ec97a0",
  sign: "1501339847302-ac426a4a7cbb",
  bakery: "1517433670267-08bbd4be890f",
  cheers: "1495474472287-4d71bcdd2085",
  terrace: "1559925393-8be0ec4767c8",
  barista: "1497935586351-b67a49e012bf",
};
