using Cafebee.Api.Validation;
using System.ComponentModel.DataAnnotations;
using Cafebee.Api.Models;

namespace Cafebee.Api.DTOs;

/// <summary>Name and Description are in the request's language; Translations has every language (for staff).</summary>
public record CategoryDto(int Id, string Name, string Description, string Icon, int SortOrder, int ItemCount,
    IReadOnlyDictionary<string, LocalizedText> Translations);

public record CategoryRequest : IValidatableObject
{
    [Required, TrimmedLength(2, 60)]
    public string Name { get; init; } = string.Empty;

    [TrimmedLength(0, 250)]
    public string Description { get; init; } = string.Empty;

    [IconName]
    public string Icon { get; init; } = "restaurant";

    [Range(0, 999)]
    public int SortOrder { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext) =>
        TranslationRules.Check(Translations, 60, 250);

    /// <summary>Optional: { "es": { "name": "…", "description": "…" }, … }. Null keeps the current ones.</summary>
    public Dictionary<string, LocalizedText>? Translations { get; init; }
}
