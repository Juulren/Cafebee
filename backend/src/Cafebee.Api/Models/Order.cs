using Cafebee.Api.Localization;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Api.Models;

/// <summary>
/// A customer order. Owns its items and protects its own rules:
/// the total is always derived from the items, and the status can only move forward.
/// </summary>
public class Order : BaseEntity
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> AllowedTransitions = new()
    {
        [OrderStatus.Pending] = [OrderStatus.Preparing, OrderStatus.Cancelled],
        [OrderStatus.Preparing] = [OrderStatus.Ready, OrderStatus.Cancelled],
        [OrderStatus.Ready] = [OrderStatus.Completed],
        [OrderStatus.Completed] = [],
        [OrderStatus.Cancelled] = []
    };

    public string TrackingCode { get; private set; } = ReferenceCode.New();
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public OrderType Type { get; set; } = OrderType.TakeAway;
    public int? TableNumber { get; set; }
    public string? Notes { get; set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public decimal Total { get; private set; }

    public List<OrderItem> Items { get; private set; } = [];

    public void AddItem(MenuItem menuItem, int quantity)
    {
        if (!menuItem.IsAvailable)
            throw new BusinessRuleException(Messages.Get("'{0}' is sold out right now.", menuItem.LocalizedName()));
        if (quantity is < 1 or > 20)
            throw new BusinessRuleException(Messages.Get("Quantity must be between 1 and 20."));

        var existing = Items.FirstOrDefault(i => i.MenuItemId == menuItem.Id);
        var wanted = quantity + (existing?.Quantity ?? 0);
        if (wanted > menuItem.Stock)
            throw new BusinessRuleException(StockMessage(menuItem.LocalizedName(), menuItem.Stock));

        if (existing is not null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            Items.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                MenuItemName = menuItem.Name,
                UnitPrice = menuItem.Price,
                Quantity = quantity
            });
        }

        RecalculateTotal();
    }

    public void ClearItems()
    {
        Items.Clear();
        RecalculateTotal();
    }

    public bool CanChangeTo(OrderStatus next) => AllowedTransitions[Status].Contains(next);

    public void ChangeStatus(OrderStatus next)
    {
        if (next == Status) return;
        if (!CanChangeTo(next))
            throw new BusinessRuleException(Messages.Get("An order cannot go from {0} to {1}.", Messages.Status(Status), Messages.Status(next)));
        Status = next;
    }

    public bool IsEditable => Status == OrderStatus.Pending;

    private void RecalculateTotal() => Total = Items.Sum(i => i.Subtotal);

    public static string StockMessage(string itemName, int left) => left <= 0
        ? Messages.Get("'{0}' is sold out right now.", itemName)
        : Messages.Get("Only {0} '{1}' left. Please lower the quantity.", left, itemName);
}
