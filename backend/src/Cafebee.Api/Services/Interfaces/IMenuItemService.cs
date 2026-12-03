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
}
