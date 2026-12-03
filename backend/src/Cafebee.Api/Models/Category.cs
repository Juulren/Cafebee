namespace Cafebee.Api.Models;

public class Category : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    /// <summary>Material Symbols icon name shown next to the category, e.g. "coffee".</summary>
    public string Icon { get; set; } = "restaurant";

    public int SortOrder { get; set; }

    /// <summary>Name and description in other languages, keyed by language code.</summary>
    public Dictionary<string, LocalizedText> Translations { get; set; } = new();

    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
