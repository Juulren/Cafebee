namespace Cafebee.Api.Models;

/// <summary>
/// Common fields shared by every table. Timestamps are filled in by the DbContext.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
