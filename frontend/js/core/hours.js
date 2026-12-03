import { CAFE } from "../config.js";

const toMinutes = (hhmm) => {
  const [h, m] = hhmm.split(":").map(Number);
  return h * 60 + m;
};

/** Is the café open right now, and what should the badge say? */
export function openStatus(now = new Date()) {
  const today = CAFE.hours.find((h) => h.day === now.getDay());
  const minutes = now.getHours() * 60 + now.getMinutes();
  const opens = toMinutes(today.opens);
  const closes = toMinutes(today.closes);

  if (minutes >= opens && minutes < closes) {
    const left = closes - minutes;
    return { isOpen: true, label: left <= 60 ? `Open, closes at ${today.closes}` : `Open until ${today.closes}` };
  }
  if (minutes < opens) return { isOpen: false, label: `Closed, opens at ${today.opens}` };

  const tomorrow = CAFE.hours.find((h) => h.day === (now.getDay() + 1) % 7);
  return { isOpen: false, label: `Closed, opens tomorrow at ${tomorrow.opens}` };
}
