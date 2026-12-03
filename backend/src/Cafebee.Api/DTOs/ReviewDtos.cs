using System.ComponentModel.DataAnnotations;

namespace Cafebee.Api.DTOs;

public record ReviewDto(int Id, string AuthorName, int Rating, string Comment, bool IsApproved, DateTime CreatedAt);

public record ReviewSummaryDto(double AverageRating, int TotalReviews);

public record CreateReviewRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string AuthorName { get; init; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; init; }

    [Required, StringLength(500, MinimumLength = 10)]
    public string Comment { get; init; } = string.Empty;
}

public record UpdateReviewRequest : CreateReviewRequest
{
    public bool IsApproved { get; init; }
}
