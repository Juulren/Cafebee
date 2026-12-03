using Cafebee.Api.Localization;
using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Mappings;
using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

/// <summary>
/// Orders and their effect on stock. Every stock change happens inside one transaction with the
/// order itself, and is announced to connected browsers only after it's committed.
/// </summary>
public class OrderService(
    IOrderRepository orders,
    IMenuItemRepository menuItems,
    IUnitOfWork unitOfWork,
    IStockNotifier stockNotifier) : IOrderService
{
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync(OrderStatus? status, CancellationToken ct = default)
    {
        var list = await orders.GetAllWithItemsAsync(status, ct);
        var names = await ItemNamesAsync(list, ct);
        return list.Select(o => o.ToDto(names)).ToList();
    }

    public async Task<OrderDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        await ToDtoAsync(await FindAsync(id, ct), ct);

    public async Task<OrderTrackingDto> TrackAsync(string trackingCode, CancellationToken ct = default)
    {
        var order = await orders.GetByTrackingCodeAsync(trackingCode.Trim(), ct)
                    ?? throw new NotFoundException("Order", trackingCode);
        return order.ToTrackingDto(await ItemNamesAsync([order], ct));
    }

    public async Task<OrderDto> CreateAsync(OrderRequest request, CancellationToken ct = default)
    {
        var order = new Order();
        order.ApplyCustomer(request);

        await unitOfWork.InTransactionAsync(async () =>
        {
            await AddLinesAsync(order, request.Items, ct);
            await TakeStockAsync(order, ct);
            await orders.AddAsync(order, ct);
            await orders.SaveChangesAsync(ct);
            return true;
        }, ct);

        await AnnounceStockAsync(order.Items.Select(i => i.MenuItemId), ct);
        return await ToDtoAsync(order, ct);
    }

    public async Task<OrderDto> UpdateAsync(int id, OrderRequest request, CancellationToken ct = default)
    {
        var order = await FindAsync(id, ct);
        if (!order.IsEditable)
            throw new BusinessRuleException(Messages.Get("Only pending orders can be edited. This order is {0}.", Messages.Status(order.Status)));

        var touched = order.Items.Select(i => i.MenuItemId).ToList();

        await unitOfWork.InTransactionAsync(async () =>
        {
            // Give back what the order had, then take what it has now.
            await ReturnStockAsync(order, ct);
            order.ApplyCustomer(request);
            order.ClearItems();
            await AddLinesAsync(order, request.Items, ct);
            await TakeStockAsync(order, ct);
            await orders.SaveChangesAsync(ct);
            return true;
        }, ct);

        await AnnounceStockAsync(touched.Concat(order.Items.Select(i => i.MenuItemId)), ct);
        return await ToDtoAsync(order, ct);
    }

    public async Task<OrderDto> ChangeStatusAsync(int id, OrderStatus status, CancellationToken ct = default)
    {
        var order = await FindAsync(id, ct);
        var cancelling = status == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled;

        await unitOfWork.InTransactionAsync(async () =>
        {
            order.ChangeStatus(status);
            if (cancelling) await ReturnStockAsync(order, ct);
            await orders.SaveChangesAsync(ct);
            return true;
        }, ct);

        if (cancelling) await AnnounceStockAsync(order.Items.Select(i => i.MenuItemId), ct);
        return await ToDtoAsync(order, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var order = await FindAsync(id, ct);
        orders.Remove(order);
        await orders.SaveChangesAsync(ct);
    }

    private async Task<Order> FindAsync(int id, CancellationToken ct) =>
        await orders.GetWithItemsAsync(id, ct) ?? throw new NotFoundException("Order", id);

    /// <summary>Prices always come from the menu, never from the client.</summary>
    private async Task AddLinesAsync(Order order, IEnumerable<OrderLineRequest> lines, CancellationToken ct)
    {
        var lineList = lines.ToList();
        var menu = (await menuItems.GetByIdsAsync(lineList.Select(l => l.MenuItemId), ct))
            .ToDictionary(m => m.Id);

        foreach (var line in lineList)
        {
            if (!menu.TryGetValue(line.MenuItemId, out var menuItem))
                throw new BusinessRuleException(Messages.Get("Menu item {0} does not exist.", line.MenuItemId));
            order.AddItem(menuItem, line.Quantity);
        }
    }

    /// <summary>
    /// Takes stock atomically for every line. If another customer got the last units first,
    /// throws, and the surrounding transaction undoes anything already taken.
    /// </summary>
    private async Task TakeStockAsync(Order order, CancellationToken ct)
    {
        foreach (var line in order.Items)
        {
            if (await menuItems.TryTakeStockAsync(line.MenuItemId, line.Quantity, ct)) continue;

            var left = (await menuItems.GetStockLevelsAsync([line.MenuItemId], ct)).FirstOrDefault();
            var available = left is { IsAvailable: true } ? left.Stock : 0;
            throw new BusinessRuleException(Order.StockMessage(line.MenuItemName, available));
        }
    }

    private async Task ReturnStockAsync(Order order, CancellationToken ct)
    {
        foreach (var line in order.Items)
            await menuItems.ReturnStockAsync(line.MenuItemId, line.Quantity, ct);
    }

    private async Task<OrderDto> ToDtoAsync(Order order, CancellationToken ct) =>
        order.ToDto(await ItemNamesAsync([order], ct));

    /// <summary>
    /// Order lines keep the English name they were ordered with; this shows them in the
    /// request's language when the item still exists on the menu.
    /// </summary>
    private async Task<Func<OrderItem, string>?> ItemNamesAsync(IEnumerable<Order> list, CancellationToken ct)
    {
        if (Language.Current == Language.Default) return null;
        var ids = list.SelectMany(o => o.Items).Select(i => i.MenuItemId).Distinct().ToList();
        if (ids.Count == 0) return null;
        var names = (await menuItems.GetByIdsAsync(ids, ct)).ToDictionary(m => m.Id, m => m.LocalizedName());
        return line => names.TryGetValue(line.MenuItemId, out var name) ? name : line.MenuItemName;
    }

    private async Task AnnounceStockAsync(IEnumerable<int> menuItemIds, CancellationToken ct) =>
        stockNotifier.Publish(await menuItems.GetStockLevelsAsync(menuItemIds, ct));
}
