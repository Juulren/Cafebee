namespace Cafebee.Api.Models;

public class MenuItem : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public int? Calories { get; set; }
    public bool IsAvailable { get; set; } = true;

    /// <summary>Units left today. When it reaches 0 the item is marked unavailable until staff restock it.</summary>
    public int Stock { get; set; }
    public bool IsFeatured { get; set; }
    public bool IsVegan { get; set; }

    /// <summary>
    /// Name and description in other languages, keyed by language code ("es", "pt", "fr").
    /// Name and Description above are the English originals.
    /// </summary>
    public Dictionary<string, LocalizedText> Translations { get; set; } = new();

    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
