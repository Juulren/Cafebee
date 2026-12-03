using System.ComponentModel.DataAnnotations;
using Cafebee.Api.Localization;
using Cafebee.Api.Models;

namespace Cafebee.Api.Validation;

/// <summary>Checks the translations staff send for menu items and categories.</summary>
public static class TranslationRules
{
    public static IEnumerable<ValidationResult> Check(
        Dictionary<string, LocalizedText>? translations, int maxName, int maxDescription)
    {
        if (translations is null) yield break;
        foreach (var (code, text) in translations)
        {
            var member = $"Translations.{code}";
            if (!Language.Supported.Contains(code))
            {
                yield return new ValidationResult(Messages.Get("'{0}' isn't a supported language.", code), [member]);
                continue;
            }
            if ((text?.Name?.Trim().Length ?? 0) > maxName)
                yield return new ValidationResult(Messages.Get("Names can be at most {0} characters.", maxName), [member]);
            if ((text?.Description?.Trim().Length ?? 0) > maxDescription)
                yield return new ValidationResult(Messages.Get("Descriptions can be at most {0} characters.", maxDescription), [member]);
        }
    }
}
