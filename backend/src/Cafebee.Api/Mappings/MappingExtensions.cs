using Cafebee.Api.DTOs;
using Cafebee.Api.Localization;
using Cafebee.Api.Models;

namespace Cafebee.Api.Mappings;

/// <summary>Converts entities to the DTOs the API returns, and requests to entities.</summary>
public static class MappingExtensions
{
    public static CategoryDto ToDto(this Category c, int itemCount = 0)
    {
        var text = c.Localized();
        return new(c.Id, text.Name, text.Description, c.Icon, c.SortOrder, itemCount,
            ContentLocalization.AllLanguages(c.Translations, c.Name, c.Description));
    }

    public static void Apply(this Category c, CategoryRequest r)
    {
        c.Name = r.Name.Trim();
        c.Description = r.Description.Trim();
        c.Icon = string.IsNullOrWhiteSpace(r.Icon) ? "restaurant" : r.Icon.Trim();
        c.SortOrder = r.SortOrder;
        if (r.Translations is not null) c.Translations = ContentLocalization.Clean(r.Translations);
    }

    public static MenuItemDto ToDto(this MenuItem m)
    {
        var text = m.Localized();
        return new(m.Id, text.Name, text.Description, m.Price, m.ImageUrl, m.Calories, m.IsAvailable, m.Stock,
            m.IsFeatured, m.IsVegan, m.CategoryId, m.Category?.Localized().Name ?? string.Empty,
            ContentLocalization.AllLanguages(m.Translations, m.Name, m.Description));
    }

    public static void Apply(this MenuItem m, MenuItemRequest r)
    {
        m.Name = r.Name.Trim();
        m.Description = r.Description.Trim();
        m.Price = Math.Round(r.Price, 2);
        m.ImageUrl = r.ImageUrl.Trim();
        m.Calories = r.Calories;
        m.Stock = r.Stock;
        // An item with no stock can't be sold, whatever the switch says.
        m.IsAvailable = r.IsAvailable && r.Stock > 0;
        m.IsFeatured = r.IsFeatured;
        m.IsVegan = r.IsVegan;
        m.CategoryId = r.CategoryId;
        if (r.Translations is not null) m.Translations = ContentLocalization.Clean(r.Translations);
    }

    /// <summary>itemName gives the line's name in the request's language (defaults to the name saved with the order).</summary>
    public static OrderItemDto ToDto(this OrderItem i, Func<OrderItem, string>? itemName = null) =>
        new(i.MenuItemId, itemName?.Invoke(i) ?? i.MenuItemName, i.UnitPrice, i.Quantity, i.Subtotal);

    public static OrderDto ToDto(this Order o, Func<OrderItem, string>? itemName = null) =>
        new(o.Id, o.TrackingCode, o.CustomerName, o.CustomerPhone, o.Type, o.TableNumber, o.Notes,
            o.Status, o.Total, o.CreatedAt, o.Items.Select(i => i.ToDto(itemName)).ToList());

    public static OrderTrackingDto ToTrackingDto(this Order o, Func<OrderItem, string>? itemName = null) =>
        new(o.TrackingCode, o.CustomerName.Split(' ', 2)[0], o.Type, o.Status, o.Total, o.CreatedAt,
            o.Items.Select(i => i.ToDto(itemName)).ToList());

    public static void ApplyCustomer(this Order o, OrderRequest r)
    {
        o.CustomerName = r.CustomerName.Trim();
        o.CustomerPhone = r.CustomerPhone.Trim();
        o.Type = r.Type;
        o.TableNumber = r.Type == Models.Enums.OrderType.DineIn ? r.TableNumber : null;
        o.Notes = string.IsNullOrWhiteSpace(r.Notes) ? null : r.Notes.Trim();
    }

    public static ReservationDto ToDto(this Reservation r) =>
        new(r.Id, r.Code, r.CustomerName, r.Email, r.Phone, r.Date, r.Time, r.PartySize, r.Notes, r.Status, r.CreatedAt);

    public static ReservationLookupDto ToLookupDto(this Reservation r) =>
        new(r.Code, r.CustomerName, r.Date, r.Time, r.PartySize, r.Status);

    public static void Apply(this Reservation res, ReservationRequest r)
    {
        res.CustomerName = r.CustomerName.Trim();
        res.Email = r.Email.Trim();
        res.Phone = r.Phone.Trim();
        // [Required] has already rejected requests without a date or time.
        res.Date = r.Date!.Value;
        res.Time = r.Time!.Value;
        res.PartySize = r.PartySize;
        res.Notes = string.IsNullOrWhiteSpace(r.Notes) ? null : r.Notes.Trim();
    }

    public static ReviewDto ToDto(this Review r) =>
        new(r.Id, r.AuthorName, r.Rating, r.Comment, r.IsApproved, r.CreatedAt);

    public static ContactMessageDto ToDto(this ContactMessage m) =>
        new(m.Id, m.Name, m.Email, m.Subject, m.Message, m.IsRead, m.CreatedAt);

    public static StockLevelDto ToDto(this StockLevel s) => new(s.MenuItemId, s.Stock, s.IsAvailable);

    public static StockLevel ToStockLevel(this MenuItem m) => new(m.Id, m.Stock, m.IsAvailable);
}
