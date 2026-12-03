namespace Cafebee.Api.Models;

/// <summary>
/// A line in an order. Name and price are copied from the menu when ordered,
/// so later menu changes never alter past orders.
/// </summary>
public class OrderItem : BaseEntity
{
    public int OrderId { get; set; }
    public int MenuItemId { get; set; }
    public string MenuItemName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }

    public decimal Subtotal => UnitPrice * Quantity;
}
