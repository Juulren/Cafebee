using Cafebee.Api.DTOs;

namespace Cafebee.Api.Services.Interfaces;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetApprovedAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ReviewDto>> GetAllAsync(CancellationToken ct = default);
    Task<ReviewSummaryDto> GetSummaryAsync(CancellationToken ct = default);
    Task<ReviewDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ReviewDto> CreateAsync(CreateReviewRequest request, CancellationToken ct = default);
    Task<ReviewDto> UpdateAsync(int id, UpdateReviewRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
