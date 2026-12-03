using Cafebee.Api.Localization;
using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Mappings;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

public class MenuItemService(
    IMenuItemRepository menuItems,
    ICategoryRepository categories,
    IStockNotifier stockNotifier) : IMenuItemService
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
        stockNotifier.Publish([item.ToStockLevel()]);
        return await GetByIdAsync(item.Id, ct);
    }

    public async Task<MenuItemDto> UpdateAsync(int id, MenuItemRequest request, CancellationToken ct = default)
    {
        var item = await menuItems.GetByIdAsync(id, ct) ?? throw new NotFoundException("Menu item", id);
        await EnsureCategoryExistsAsync(request.CategoryId, ct);

        item.Apply(request);
        await menuItems.SaveChangesAsync(ct);
        stockNotifier.Publish([item.ToStockLevel()]);
        return await GetByIdAsync(id, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await menuItems.GetByIdAsync(id, ct) ?? throw new NotFoundException("Menu item", id);
        if (await menuItems.IsUsedInOrdersAsync(id, ct))
            throw new ConflictException(Messages.Get("'{0}' appears in past orders, so it can't be deleted. Mark it as unavailable instead.", item.Name));

        menuItems.Remove(item);
        await menuItems.SaveChangesAsync(ct);
        stockNotifier.Publish([new StockLevel(id, 0, false)]);
    }

    public async Task<IReadOnlyList<StockLevelDto>> GetStockAsync(CancellationToken ct = default) =>
        (await menuItems.GetStockLevelsAsync(null, ct)).Select(s => s.ToDto()).ToList();

    public async Task<MenuItemDto> RestockAsync(int id, int stock, CancellationToken ct = default)
    {
        if (stock < 0)
            throw new BusinessRuleException(Messages.Get("Stock can't be negative."));

        var item = await menuItems.GetByIdAsync(id, ct) ?? throw new NotFoundException("Menu item", id);
        item.Stock = stock;
        item.IsAvailable = stock > 0;
        await menuItems.SaveChangesAsync(ct);

        stockNotifier.Publish([item.ToStockLevel()]);
        return await GetByIdAsync(id, ct);
    }

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken ct)
    {
        if (!await categories.ExistsAsync(categoryId, ct))
            throw new BusinessRuleException(Messages.Get("Category {0} does not exist.", categoryId));
    }
}
