using System.ComponentModel.DataAnnotations;
using Cafebee.Api.Models;

namespace Cafebee.Api.DTOs;

/// <summary>Name and Description are in the request's language; Translations has every language (for staff).</summary>
public record CategoryDto(int Id, string Name, string Description, string Icon, int SortOrder, int ItemCount,
    IReadOnlyDictionary<string, LocalizedText> Translations);

public record CategoryRequest
{
    [Required, StringLength(60, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [StringLength(250)]
    public string Description { get; init; } = string.Empty;

    [StringLength(50)]
    public string Icon { get; init; } = "restaurant";

    [Range(0, 999)]
    public int SortOrder { get; init; }

    /// <summary>Optional: { "es": { "name": "…", "description": "…" }, … }. Null keeps the current ones.</summary>
    public Dictionary<string, LocalizedText>? Translations { get; init; }
}
