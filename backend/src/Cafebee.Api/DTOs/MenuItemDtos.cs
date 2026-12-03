using System.ComponentModel.DataAnnotations;
using Cafebee.Api.Models;

namespace Cafebee.Api.DTOs;

public record MenuItemDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string ImageUrl,
    int? Calories,
    bool IsAvailable,
    int Stock,
    bool IsFeatured,
    bool IsVegan,
    int CategoryId,
    string CategoryName,
    IReadOnlyDictionary<string, LocalizedText> Translations);

public record MenuItemRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [StringLength(400)]
    public string Description { get; init; } = string.Empty;

    [Range(0.01, 999.99)]
    public decimal Price { get; init; }

    [Required, Url, StringLength(500)]
    public string ImageUrl { get; init; } = string.Empty;

    [Range(0, 5000)]
    public int? Calories { get; init; }

    public bool IsAvailable { get; init; } = true;

    [Range(0, 9999)]
    public int Stock { get; init; }

    public bool IsFeatured { get; init; }
    public bool IsVegan { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
    public int CategoryId { get; init; }

    /// <summary>Optional: { "es": { "name": "…", "description": "…" }, … }. Null keeps the current ones.</summary>
    public Dictionary<string, LocalizedText>? Translations { get; init; }
}

public record StockLevelDto(int Id, int Stock, bool IsAvailable);

public record RestockRequest
{
    [Range(0, 9999)]
    public int Stock { get; init; }
}
