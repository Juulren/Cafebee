using Cafebee.Api.DTOs;
using Cafebee.Api.Repositories.Interfaces;

namespace Cafebee.Api.Services.Interfaces;

public interface IMenuItemService
{
    Task<IReadOnlyList<MenuItemDto>> GetAllAsync(MenuItemFilter filter, CancellationToken ct = default);
    Task<MenuItemDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<MenuItemDto> CreateAsync(MenuItemRequest request, CancellationToken ct = default);
    Task<MenuItemDto> UpdateAsync(int id, MenuItemRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);

    /// <summary>Current stock of every item (or only the given ones).</summary>
    Task<IReadOnlyList<StockLevelDto>> GetStockAsync(CancellationToken ct = default);

    /// <summary>Sets the stock. Any stock above 0 puts the item back on sale; 0 takes it off.</summary>
    Task<MenuItemDto> RestockAsync(int id, int stock, CancellationToken ct = default);
}
