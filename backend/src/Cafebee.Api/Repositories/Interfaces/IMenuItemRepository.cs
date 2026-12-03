using Cafebee.Api.Models;

namespace Cafebee.Api.Repositories.Interfaces;

public record MenuItemFilter(int? CategoryId = null, string? Search = null, bool? Featured = null, bool? Available = null);

public interface IMenuItemRepository : IRepository<MenuItem>
{
    Task<IReadOnlyList<MenuItem>> GetFilteredAsync(MenuItemFilter filter, CancellationToken ct = default);
    Task<MenuItem?> GetWithCategoryAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<MenuItem>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Takes units in one atomic database update. Returns false (and changes nothing) if the item
    /// is unavailable or doesn't have enough left. Marks the item unavailable when it reaches 0.
    /// </summary>
    Task<bool> TryTakeStockAsync(int id, int quantity, CancellationToken ct = default);

    /// <summary>Puts units back (e.g. when an order is cancelled). Availability is left to staff.</summary>
    Task ReturnStockAsync(int id, int quantity, CancellationToken ct = default);

    Task<IReadOnlyList<StockLevel>> GetStockLevelsAsync(IEnumerable<int>? ids = null, CancellationToken ct = default);
}
