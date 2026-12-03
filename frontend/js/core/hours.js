import { CAFE } from "../config.js";
import { t } from "../i18n/i18n.js";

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
    return {
      isOpen: true,
      label: left <= 60 ? t("Open, closes at {time}", { time: today.closes }) : t("Open until {time}", { time: today.closes }),
    };
  }
  if (minutes < opens) return { isOpen: false, label: t("Closed, opens at {time}", { time: today.opens }) };

  const tomorrow = CAFE.hours.find((h) => h.day === (now.getDay() + 1) % 7);
  return { isOpen: false, label: t("Closed, opens tomorrow at {time}", { time: tomorrow.opens }) };
}
