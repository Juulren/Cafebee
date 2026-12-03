import { t } from "../i18n/i18n.js";

/**
 * Current weather from Open-Meteo (free, no API key): https://open-meteo.com
 */
const CODES = [
  { max: 0, label: "Clear sky", icon: "sunny" },
  { max: 3, label: "Partly cloudy", icon: "partly_cloudy_day" },
  { max: 48, label: "Foggy", icon: "foggy" },
  { max: 57, label: "Drizzle", icon: "rainy_light" },
  { max: 67, label: "Rain", icon: "rainy" },
  { max: 77, label: "Snow", icon: "weather_snowy" },
  { max: 82, label: "Showers", icon: "rainy_heavy" },
  { max: 99, label: "Thunderstorm", icon: "thunderstorm" },
];

export async function getCurrentWeather({ latitude, longitude }) {
  const url =
    `https://api.open-meteo.com/v1/forecast?latitude=${latitude}&longitude=${longitude}` +
    `&current=temperature_2m,weather_code,is_day&timezone=auto`;
  const response = await fetch(url);
  if (!response.ok) throw new Error("Weather unavailable");
  const { current } = await response.json();
  const code = CODES.find((c) => current.weather_code <= c.max) ?? CODES.at(-1);
  const icon = !current.is_day && code.icon === "sunny" ? "clear_night" : code.icon;
  return { temperature: Math.round(current.temperature_2m), label: t(code.label), icon, rainy: /rain|drizzle|shower|thunder/i.test(code.label) };
}

/** What should you order in this weather? Returns a menu item name. */
export function drinkForWeather(temperature, rainy) {
  if (temperature >= 24) return { name: "Iced Caramel Coffee", reason: t("It's warm out, so cool down with") };
  if (rainy) return { name: "Chai Tea Latte", reason: t("Rainy day? Warm up with a") };
  if (temperature <= 15) return { name: "Mocha", reason: t("Chilly today, perfect for a") };
  return { name: "Honey Bee Latte", reason: t("Lovely weather for our signature") };
}
