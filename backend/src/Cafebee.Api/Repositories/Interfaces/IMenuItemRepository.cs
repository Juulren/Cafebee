using Cafebee.Api.Models;

namespace Cafebee.Api.Repositories.Interfaces;

public record MenuItemFilter(int? CategoryId = null, string? Search = null, bool? Featured = null, bool? Available = null);

public interface IMenuItemRepository : IRepository<MenuItem>
{
    Task<IReadOnlyList<MenuItem>> GetFilteredAsync(MenuItemFilter filter, CancellationToken ct = default);
    Task<MenuItem?> GetWithCategoryAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<MenuItem>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default);
}
