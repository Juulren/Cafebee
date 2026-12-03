namespace Cafebee.Api.Models;

/// <summary>How many units of a menu item are left, and whether customers can order it.</summary>
public record StockLevel(int MenuItemId, int Stock, bool IsAvailable);
