using Cafebee.Api.Models;

namespace Cafebee.Api.Localization;

/// <summary>
/// Picks the request's language for menu content, falling back to the English original
/// (for example for items staff added without translations).
/// </summary>
public static class ContentLocalization
{
    public static LocalizedText Localized(this MenuItem item) => Pick(item.Translations, item.Name, item.Description);

    public static LocalizedText Localized(this Category category) =>
        Pick(category.Translations, category.Name, category.Description);

    public static string LocalizedName(this MenuItem item) => item.Localized().Name;

    /// <summary>Every language, English included, for the staff edit form.</summary>
    public static Dictionary<string, LocalizedText> AllLanguages(
        Dictionary<string, LocalizedText> translations, string name, string description)
    {
        var all = new Dictionary<string, LocalizedText> { [Language.Default] = new(name, description) };
        foreach (var code in Language.Supported.Where(c => c != Language.Default))
            if (translations.TryGetValue(code, out var text)) all[code] = text;
        return all;
    }

    /// <summary>Keeps only supported languages and drops empty entries.</summary>
    public static Dictionary<string, LocalizedText> Clean(Dictionary<string, LocalizedText>? translations) =>
        (translations ?? new())
            .Where(t => t.Key != Language.Default && Language.Supported.Contains(t.Key) && !string.IsNullOrWhiteSpace(t.Value?.Name))
            .ToDictionary(t => t.Key, t => new LocalizedText(t.Value.Name.Trim(), (t.Value.Description ?? "").Trim()));

    private static LocalizedText Pick(Dictionary<string, LocalizedText> translations, string name, string description)
    {
        var lang = Language.Current;
        if (lang != Language.Default && translations.TryGetValue(lang, out var text) && !string.IsNullOrWhiteSpace(text.Name))
            return new LocalizedText(text.Name, string.IsNullOrWhiteSpace(text.Description) ? description : text.Description);
        return new LocalizedText(name, description);
    }
}
