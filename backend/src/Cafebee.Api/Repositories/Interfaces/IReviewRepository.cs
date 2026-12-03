using Cafebee.Api.Models;

namespace Cafebee.Api.Repositories.Interfaces;

public interface IReviewRepository : IRepository<Review>
{
    Task<IReadOnlyList<Review>> GetApprovedAsync(CancellationToken ct = default);
    Task<(double Average, int Count)> GetApprovedSummaryAsync(CancellationToken ct = default);
}
