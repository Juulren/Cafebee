using Cafebee.Api.Localization;
using Cafebee.Api.Validation;
using System.ComponentModel.DataAnnotations;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Api.DTOs;

public record OrderItemDto(int MenuItemId, string MenuItemName, decimal UnitPrice, int Quantity, decimal Subtotal);

public record OrderDto(
    int Id,
    string TrackingCode,
    string CustomerName,
    string CustomerPhone,
    OrderType Type,
    int? TableNumber,
    string? Notes,
    OrderStatus Status,
    decimal Total,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items);

/// <summary>What a customer sees when tracking an order: no phone number.</summary>
public record OrderTrackingDto(
    string TrackingCode,
    string CustomerFirstName,
    OrderType Type,
    OrderStatus Status,
    decimal Total,
    DateTime CreatedAt,
    IReadOnlyList<OrderItemDto> Items);

public record OrderLineRequest
{
    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(BuiltInMessages), ErrorMessageResourceName = nameof(BuiltInMessages.ChooseMenuItem))]
    public int MenuItemId { get; init; }

    [Range(1, 20)]
    public int Quantity { get; init; } = 1;
}

public record OrderRequest : IValidatableObject
{
    [Required, PersonName]
    public string CustomerName { get; init; } = string.Empty;

    [Required, PhoneNumber]
    public string CustomerPhone { get; init; } = string.Empty;

    public OrderType Type { get; init; } = OrderType.TakeAway;

    [Range(1, 50)]
    public int? TableNumber { get; init; }

    [TrimmedLength(0, 300)]
    public string? Notes { get; init; }

    [Required]
    public List<OrderLineRequest> Items { get; init; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Type == OrderType.DineIn && TableNumber is null)
            yield return new ValidationResult(Messages.Get("Dine-in orders need a table number."), [nameof(TableNumber)]);
        if (Items.Count == 0)
            yield return new ValidationResult(Messages.Get("Add at least one item to the order."), [nameof(Items)]);
        if (Items.Count > 30)
            yield return new ValidationResult(Messages.Get("An order can have at most {0} different items.", 30), [nameof(Items)]);
    }
}

public record OrderStatusRequest
{
    [Required, EnumDataType(typeof(OrderStatus))]
    public OrderStatus Status { get; init; }
}
