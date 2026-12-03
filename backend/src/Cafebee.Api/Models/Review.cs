namespace Cafebee.Api.Models;

/// <summary>A customer review. New reviews wait for staff approval before they are shown.</summary>
public class Review : BaseEntity
{
    public string AuthorName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
}
