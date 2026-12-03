using Cafebee.Api.Data;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Repositories;

public class MenuItemRepository(CafebeeDbContext context) : Repository<MenuItem>(context), IMenuItemRepository
{
    public async Task<IReadOnlyList<MenuItem>> GetFilteredAsync(MenuItemFilter filter, CancellationToken ct = default)
    {
        var query = Set.AsNoTracking().Include(m => m.Category).AsQueryable();

        if (filter.CategoryId is { } categoryId)
            query = query.Where(m => m.CategoryId == categoryId);
        if (filter.Featured is { } featured)
            query = query.Where(m => m.IsFeatured == featured);
        if (filter.Available is { } available)
            query = query.Where(m => m.IsAvailable == available);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(term) || m.Description.ToLower().Contains(term));
        }

        return await query
            .OrderBy(m => m.Category!.SortOrder)
            .ThenBy(m => m.Name)
            .ToListAsync(ct);
    }

    public Task<MenuItem?> GetWithCategoryAsync(int id, CancellationToken ct = default) =>
        Set.Include(m => m.Category).FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<IReadOnlyList<MenuItem>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.Distinct().ToList();
        // Read-only and fresh: stock may have just been changed by an atomic update.
        return await Set.AsNoTracking().Where(m => idList.Contains(m.Id)).ToListAsync(ct);
    }

    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default) =>
        Context.OrderItems.AnyAsync(i => i.MenuItemId == id, ct);

    public async Task<bool> TryTakeStockAsync(int id, int quantity, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        // "UPDATE ... WHERE Stock >= quantity" is atomic, so two customers can't both buy the last unit.
        var taken = await Set
            .Where(m => m.Id == id && m.IsAvailable && m.Stock >= quantity)
            .ExecuteUpdateAsync(u => u
                .SetProperty(m => m.Stock, m => m.Stock - quantity)
                .SetProperty(m => m.UpdatedAt, now), ct);

        if (taken == 0) return false;

        await Set
            .Where(m => m.Id == id && m.Stock == 0)
            .ExecuteUpdateAsync(u => u.SetProperty(m => m.IsAvailable, false), ct);
        return true;
    }

    public async Task ReturnStockAsync(int id, int quantity, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        await Set
            .Where(m => m.Id == id)
            .ExecuteUpdateAsync(u => u
                .SetProperty(m => m.Stock, m => m.Stock + quantity)
                .SetProperty(m => m.UpdatedAt, now), ct);
    }

    public async Task<IReadOnlyList<StockLevel>> GetStockLevelsAsync(IEnumerable<int>? ids = null, CancellationToken ct = default)
    {
        var query = Set.AsNoTracking();
        if (ids is not null)
        {
            var idList = ids.Distinct().ToList();
            query = query.Where(m => idList.Contains(m.Id));
        }
        return await query
            .OrderBy(m => m.Id)
            .Select(m => new StockLevel(m.Id, m.Stock, m.IsAvailable))
            .ToListAsync(ct);
    }
}
