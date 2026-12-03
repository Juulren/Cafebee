using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Mappings;
using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

public class OrderService(IOrderRepository orders, IMenuItemRepository menuItems) : IOrderService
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
        await AddLinesAsync(order, request.Items, ct);

        await orders.AddAsync(order, ct);
        await orders.SaveChangesAsync(ct);
        return order.ToDto();
    }

    public async Task<OrderDto> UpdateAsync(int id, OrderRequest request, CancellationToken ct = default)
    {
        var order = await FindAsync(id, ct);
        if (!order.IsEditable)
            throw new BusinessRuleException($"Only pending orders can be edited. This order is {order.Status}.");

        order.ApplyCustomer(request);
        order.ClearItems();
        await AddLinesAsync(order, request.Items, ct);

        await orders.SaveChangesAsync(ct);
        return order.ToDto();
    }

    public async Task<OrderDto> ChangeStatusAsync(int id, OrderStatus status, CancellationToken ct = default)
    {
        var order = await FindAsync(id, ct);
        order.ChangeStatus(status);
        await orders.SaveChangesAsync(ct);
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
}
