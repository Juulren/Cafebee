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
        return list.Select(o => o.ToDto()).ToList();
    }

    public async Task<OrderDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await FindAsync(id, ct)).ToDto();

    public async Task<OrderTrackingDto> TrackAsync(string trackingCode, CancellationToken ct = default)
    {
        var order = await orders.GetByTrackingCodeAsync(trackingCode.Trim(), ct)
                    ?? throw new NotFoundException("Order", trackingCode);
        return order.ToTrackingDto();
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
        return order.ToDto();
    }

    public async Task<OrderDto> UpdateAsync(int id, OrderRequest request, CancellationToken ct = default)
    {
        var order = await FindAsync(id, ct);
        if (!order.IsEditable)
            throw new BusinessRuleException($"Only pending orders can be edited. This order is {order.Status}.");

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
        return order.ToDto();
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
        return order.ToDto();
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
                throw new BusinessRuleException($"Menu item {line.MenuItemId} does not exist.");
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

    private async Task AnnounceStockAsync(IEnumerable<int> menuItemIds, CancellationToken ct) =>
        stockNotifier.Publish(await menuItems.GetStockLevelsAsync(menuItemIds, ct));
}
