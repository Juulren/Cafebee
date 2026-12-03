using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Mappings;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

public class MenuItemService(IMenuItemRepository menuItems, ICategoryRepository categories) : IMenuItemService
{
    public async Task<IReadOnlyList<MenuItemDto>> GetAllAsync(MenuItemFilter filter, CancellationToken ct = default)
    {
        var items = await menuItems.GetFilteredAsync(filter, ct);
        return items.Select(m => m.ToDto()).ToList();
    }

    public async Task<MenuItemDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var item = await menuItems.GetWithCategoryAsync(id, ct) ?? throw new NotFoundException("Menu item", id);
        return item.ToDto();
    }

    public async Task<MenuItemDto> CreateAsync(MenuItemRequest request, CancellationToken ct = default)
    {
        await EnsureCategoryExistsAsync(request.CategoryId, ct);

        var item = new MenuItem();
        item.Apply(request);
        await menuItems.AddAsync(item, ct);
        await menuItems.SaveChangesAsync(ct);
        return await GetByIdAsync(item.Id, ct);
    }

    public async Task<MenuItemDto> UpdateAsync(int id, MenuItemRequest request, CancellationToken ct = default)
    {
        var item = await menuItems.GetByIdAsync(id, ct) ?? throw new NotFoundException("Menu item", id);
        await EnsureCategoryExistsAsync(request.CategoryId, ct);

        item.Apply(request);
        await menuItems.SaveChangesAsync(ct);
        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await menuItems.GetByIdAsync(id, ct) ?? throw new NotFoundException("Menu item", id);
        if (await menuItems.IsUsedInOrdersAsync(id, ct))
            throw new ConflictException($"'{item.Name}' appears in past orders, so it can't be deleted. Mark it as unavailable instead.");

        menuItems.Remove(item);
        await menuItems.SaveChangesAsync(ct);
    }

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken ct)
    {
        if (!await categories.ExistsAsync(categoryId, ct))
            throw new BusinessRuleException($"Category {categoryId} does not exist.");
    }
}
