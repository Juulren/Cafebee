using Cafebee.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace Cafebee.Api.DTOs;

public record ReviewDto(int Id, string AuthorName, int Rating, string Comment, bool IsApproved, DateTime CreatedAt);

public record ReviewSummaryDto(double AverageRating, int TotalReviews);

public record CreateReviewRequest
{
    [Required, PersonName]
    public string AuthorName { get; init; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; init; }

    [Required, TrimmedLength(10, 500)]
    public string Comment { get; init; } = string.Empty;
}

public record UpdateReviewRequest : CreateReviewRequest
{
    public bool IsApproved { get; init; }
}
