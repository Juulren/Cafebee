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
        return await Set.Where(m => idList.Contains(m.Id)).ToListAsync(ct);
    }

    public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default) =>
        Context.OrderItems.AnyAsync(i => i.MenuItemId == id, ct);
}
