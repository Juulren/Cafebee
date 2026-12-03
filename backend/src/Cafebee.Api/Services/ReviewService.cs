using Cafebee.Api.Localization;
using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Mappings;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

public class ReviewService(IReviewRepository reviews) : IReviewService
{
    public async Task<IReadOnlyList<ReviewDto>> GetApprovedAsync(CancellationToken ct = default) =>
        (await reviews.GetApprovedAsync(ct)).Select(r => r.ToDto()).ToList();

    public async Task<IReadOnlyList<ReviewDto>> GetAllAsync(CancellationToken ct = default) =>
        (await reviews.GetAllAsync(ct)).Select(r => r.ToDto()).ToList();

    public async Task<ReviewSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var (average, count) = await reviews.GetApprovedSummaryAsync(ct);
        return new ReviewSummaryDto(average, count);
    }

    public async Task<ReviewDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await FindAsync(id, ct)).ToDto();

    /// <summary>New reviews are hidden until a staff member approves them.</summary>
    public async Task<ReviewDto> CreateAsync(CreateReviewRequest request, CancellationToken ct = default)
    {
        EnsureValidRating(request.Rating);
        var review = new Review
        {
            AuthorName = request.AuthorName.Trim(),
            Rating = request.Rating,
            Comment = request.Comment.Trim(),
            IsApproved = false
        };
        await reviews.AddAsync(review, ct);
        await reviews.SaveChangesAsync(ct);
        return review.ToDto();
    }

    public async Task<ReviewDto> UpdateAsync(int id, UpdateReviewRequest request, CancellationToken ct = default)
    {
        EnsureValidRating(request.Rating);
        var review = await FindAsync(id, ct);
        review.AuthorName = request.AuthorName.Trim();
        review.Rating = request.Rating;
        review.Comment = request.Comment.Trim();
        review.IsApproved = request.IsApproved;
        await reviews.SaveChangesAsync(ct);
        return review.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var review = await FindAsync(id, ct);
        reviews.Remove(review);
        await reviews.SaveChangesAsync(ct);
    }

    private static void EnsureValidRating(int rating)
    {
        if (rating is < 1 or > 5)
            throw new BusinessRuleException(Messages.Get("Rating must be between 1 and 5 stars."));
    }

    private async Task<Review> FindAsync(int id, CancellationToken ct) =>
        await reviews.GetByIdAsync(id, ct) ?? throw new NotFoundException("Review", id);
}
