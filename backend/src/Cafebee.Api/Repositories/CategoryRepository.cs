using Cafebee.Api.Data;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Repositories;

public class CategoryRepository(CafebeeDbContext context) : Repository<Category>(context), ICategoryRepository
{
    public override async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToListAsync(ct);

    public async Task<IReadOnlyList<(Category Category, int ItemCount)>> GetAllWithItemCountAsync(CancellationToken ct = default)
    {
        var rows = await Set.AsNoTracking()
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new { Category = c, Count = c.MenuItems.Count })
            .ToListAsync(ct);
        return rows.Select(r => (r.Category, r.Count)).ToList();
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken ct = default) =>
        Set.AnyAsync(c => c.Name.ToLower() == name.ToLower() && c.Id != excludeId, ct);

    public Task<bool> HasMenuItemsAsync(int id, CancellationToken ct = default) =>
        Context.MenuItems.AnyAsync(m => m.CategoryId == id, ct);
}
