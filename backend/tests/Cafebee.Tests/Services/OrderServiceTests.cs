using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Repositories;
using Cafebee.Api.Services;
using Cafebee.Tests.Support;

namespace Cafebee.Tests.Services;

public class OrderServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly OrderService _service;
    private readonly StockNotifier _notifier = new();

    public OrderServiceTests()
    {
        _service = new OrderService(new OrderRepository(_db.Context), new MenuItemRepository(_db.Context),
            new UnitOfWork(_db.Context), _notifier);
    }

    [Fact]
    public async Task Create_UsesCurrentMenuPrices()
    {
        var coffee = await _db.AddCategoryAsync();
        var latte = await _db.AddMenuItemAsync(coffee, "Latte", 4.00m);
        var espresso = await _db.AddMenuItemAsync(coffee, "Espresso", 2.50m);

        var order = await _service.CreateAsync(Request((latte.Id, 2), (espresso.Id, 1)));

        Assert.Equal(10.50m, order.Total);
        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.False(string.IsNullOrEmpty(order.TrackingCode));
    }

    [Fact]
    public async Task Create_WithUnknownMenuItem_IsRejected()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(Request((999, 1))));
    }

    [Fact]
    public async Task Create_WithSoldOutItem_IsRejected()
    {
        var bakery = await _db.AddCategoryAsync("Bakery");
        var loaf = await _db.AddMenuItemAsync(bakery, "Rye Loaf", 6.50m, available: false);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.CreateAsync(Request((loaf.Id, 1))));
    }

    [Fact]
    public async Task Update_AfterKitchenStarted_IsRejected()
    {
        var coffee = await _db.AddCategoryAsync();
        var latte = await _db.AddMenuItemAsync(coffee, "Latte", 4.00m);
        var order = await _service.CreateAsync(Request((latte.Id, 1)));
        await _service.ChangeStatusAsync(order.Id, OrderStatus.Preparing);

        await Assert.ThrowsAsync<BusinessRuleException>(() => _service.UpdateAsync(order.Id, Request((latte.Id, 3))));
    }

    [Fact]
    public async Task Track_IsCaseInsensitive_AndHidesPhone()
    {
        var coffee = await _db.AddCategoryAsync();
        var latte = await _db.AddMenuItemAsync(coffee, "Latte", 4.00m);
        var order = await _service.CreateAsync(Request((latte.Id, 1)));

        var tracked = await _service.TrackAsync(order.TrackingCode.ToLower());

        Assert.Equal("Ana", tracked.CustomerFirstName);
        Assert.Equal(order.Total, tracked.Total);
    }

    private static OrderRequest Request(params (int MenuItemId, int Quantity)[] lines) => new()
    {
        CustomerName = "Ana Torres",
        CustomerPhone = "555-0101",
        Items = lines.Select(l => new OrderLineRequest { MenuItemId = l.MenuItemId, Quantity = l.Quantity }).ToList()
    };

    public void Dispose() => _db.Dispose();
}
