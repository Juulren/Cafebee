import { LANGUAGES, t } from "../i18n/i18n.js";

const OTHER_LANGUAGES = LANGUAGES.filter((l) => l.code !== "en");

/** Extra form fields: name (and description) for every language besides English. */
export function translationFields({ withDescription = true } = {}) {
  return OTHER_LANGUAGES.flatMap((l) => [
    { name: `tr_${l.code}_name`, label: t("Name in {language}", { language: l.name }), raw: true, maxLength: 80 },
    ...(withDescription
      ? [{ name: `tr_${l.code}_description`, label: t("Description in {language}", { language: l.name }), raw: true, type: "textarea", maxLength: 400 }]
      : []),
  ]);
}

/**
 * Form values for an item/category from the API: English originals in name/description,
 * other languages in tr_<code>_name / tr_<code>_description.
 */
export function translationValues(record) {
  const all = record?.translations ?? {};
  const values = {};
  if (all.en) {
    values.name = all.en.name;
    values.description = all.en.description;
  }
  for (const l of OTHER_LANGUAGES) {
    values[`tr_${l.code}_name`] = all[l.code]?.name ?? "";
    values[`tr_${l.code}_description`] = all[l.code]?.description ?? "";
  }
  return values;
}

/** Turns the form's tr_ fields back into { es: { name, description }, ... } for the API. */
export function readTranslations(values) {
  const result = {};
  for (const l of OTHER_LANGUAGES) {
    const name = values[`tr_${l.code}_name`];
    if (name) result[l.code] = { name, description: values[`tr_${l.code}_description`] ?? "" };
  }
  return result;
}
