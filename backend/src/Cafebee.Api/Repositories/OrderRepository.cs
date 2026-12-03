using Cafebee.Api.Data;
using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Repositories;

public class OrderRepository(CafebeeDbContext context) : Repository<Order>(context), IOrderRepository
{
    public async Task<IReadOnlyList<Order>> GetAllWithItemsAsync(OrderStatus? status = null, CancellationToken ct = default)
    {
        var query = Set.AsNoTracking().Include(o => o.Items).AsQueryable();
        if (status is { } s)
            query = query.Where(o => o.Status == s);
        return await query.OrderByDescending(o => o.CreatedAt).ToListAsync(ct);
    }

    public Task<Order?> GetWithItemsAsync(int id, CancellationToken ct = default) =>
        Set.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id, ct);

    public Task<Order?> GetByTrackingCodeAsync(string code, CancellationToken ct = default) =>
        Set.AsNoTracking().Include(o => o.Items)
           .FirstOrDefaultAsync(o => o.TrackingCode == code.ToUpper(), ct);
}
