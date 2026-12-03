using Cafebee.Api.Data;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Repositories;

public class ReviewRepository(CafebeeDbContext context) : Repository<Review>(context), IReviewRepository
{
    public async Task<IReadOnlyList<Review>> GetApprovedAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().Where(r => r.IsApproved).OrderByDescending(r => r.CreatedAt).ToListAsync(ct);

    public async Task<(double Average, int Count)> GetApprovedSummaryAsync(CancellationToken ct = default)
    {
        var approved = Set.Where(r => r.IsApproved);
        var count = await approved.CountAsync(ct);
        var average = count == 0 ? 0 : await approved.AverageAsync(r => r.Rating, ct);
        return (Math.Round(average, 1), count);
    }
}
