using System.ComponentModel.DataAnnotations;

namespace Cafebee.Api.DTOs;

public record CategoryDto(int Id, string Name, string Description, string Icon, int SortOrder, int ItemCount);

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
}
