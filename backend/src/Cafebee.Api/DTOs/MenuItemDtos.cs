using System.ComponentModel.DataAnnotations;

namespace Cafebee.Api.DTOs;

public record MenuItemDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string ImageUrl,
    int? Calories,
    bool IsAvailable,
    bool IsFeatured,
    bool IsVegan,
    int CategoryId,
    string CategoryName);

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
    public bool IsFeatured { get; init; }
    public bool IsVegan { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
    public int CategoryId { get; init; }
}
