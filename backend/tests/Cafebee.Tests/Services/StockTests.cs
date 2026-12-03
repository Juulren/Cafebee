using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Repositories;
using Cafebee.Api.Services;
using Cafebee.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Tests.Services;

public class StockTests : IDisposable
{
    private readonly TestDatabase _db = new();
    private readonly StockNotifier _notifier = new();
    private readonly OrderService _orders;
    private readonly MenuItemService _menu;

    public StockTests()
    {
        var menuRepository = new MenuItemRepository(_db.Context);
        _orders = new OrderService(new OrderRepository(_db.Context), menuRepository, new UnitOfWork(_db.Context), _notifier);
        _menu = new MenuItemService(menuRepository, new CategoryRepository(_db.Context), _notifier);
    }

    [Fact]
    public async Task PlacingAnOrder_TakesStock()
    {
        var cake = await AddAsync("Honey Cake", stock: 4);

        await _orders.CreateAsync(Request((cake.Id, 3)));

        var after = await ReadAsync(cake.Id);
        Assert.Equal(1, after.Stock);
        Assert.True(after.IsAvailable);
    }

    [Fact]
    public async Task SellingTheLastUnit_MakesItUnavailable()
    {
        var cake = await AddAsync("Honey Cake", stock: 2);

        await _orders.CreateAsync(Request((cake.Id, 2)));

        var after = await ReadAsync(cake.Id);
        Assert.Equal(0, after.Stock);
        Assert.False(after.IsAvailable);
        await Assert.ThrowsAsync<BusinessRuleException>(() => _orders.CreateAsync(Request((cake.Id, 1))));
    }

    [Fact]
    public async Task OrderingMoreThanLeft_IsRejected_AndTakesNothing()
    {
        var latte = await AddAsync("Latte", stock: 10);
        var cake = await AddAsync("Honey Cake", stock: 1);

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _orders.CreateAsync(Request((latte.Id, 2), (cake.Id, 3))));

        Assert.Contains("Only 1", error.Message);
        Assert.Equal(10, (await ReadAsync(latte.Id)).Stock); // nothing taken from the latte either
        Assert.Equal(0, await _db.Context.Orders.CountAsync());
    }

    [Fact]
    public async Task AnotherCustomerTakingTheLastUnits_RollsBackTheWholeOrder()
    {
        var latte = await AddAsync("Latte", stock: 10);
        var cake = await AddAsync("Honey Cake", stock: 2);
        var request = Request((latte.Id, 1), (cake.Id, 2));

        // Simulate a race: someone else buys the cakes right after our order was validated.
        var repository = new RaceRepository(new MenuItemRepository(_db.Context), cake.Id);
        var orders = new OrderService(new OrderRepository(_db.Context), repository, new UnitOfWork(_db.Context), _notifier);

        await Assert.ThrowsAsync<BusinessRuleException>(() => orders.CreateAsync(request));
        _db.Context.ChangeTracker.Clear();
        Assert.Equal(10, (await ReadAsync(latte.Id)).Stock);
        Assert.Equal(0, await _db.Context.Orders.CountAsync());
    }

    [Fact]
    public async Task CancellingAnOrder_ReturnsItsStock()
    {
        var cake = await AddAsync("Honey Cake", stock: 5);
        var order = await _orders.CreateAsync(Request((cake.Id, 3)));

        await _orders.ChangeStatusAsync(order.Id, OrderStatus.Cancelled);

        Assert.Equal(5, (await ReadAsync(cake.Id)).Stock);
    }

    [Fact]
    public async Task EditingAPendingOrder_SwapsTheStock()
    {
        var latte = await AddAsync("Latte", stock: 10);
        var cake = await AddAsync("Honey Cake", stock: 5);
        var order = await _orders.CreateAsync(Request((latte.Id, 4)));

        await _orders.UpdateAsync(order.Id, Request((latte.Id, 1), (cake.Id, 2)));

        Assert.Equal(9, (await ReadAsync(latte.Id)).Stock);
        Assert.Equal(3, (await ReadAsync(cake.Id)).Stock);
    }

    [Fact]
    public async Task Restocking_PutsASoldOutItemBackOnSale()
    {
        var cake = await AddAsync("Honey Cake", stock: 1);
        await _orders.CreateAsync(Request((cake.Id, 1)));
        Assert.False((await ReadAsync(cake.Id)).IsAvailable);

        var restocked = await _menu.RestockAsync(cake.Id, 12);

        Assert.Equal(12, restocked.Stock);
        Assert.True(restocked.IsAvailable);
    }

    [Fact]
    public async Task SavingAnItemWithNoStock_KeepsItUnavailable()
    {
        var cake = await AddAsync("Honey Cake", stock: 3);

        var saved = await _menu.UpdateAsync(cake.Id, new MenuItemRequest
        {
            Name = "Honey Cake", Price = 6.8m, ImageUrl = "https://example.com/cake.jpg",
            CategoryId = cake.CategoryId, Stock = 0, IsAvailable = true
        });

        Assert.False(saved.IsAvailable);
    }

    [Fact]
    public async Task Sales_AreAnnouncedToLiveSubscribers()
    {
        var cake = await AddAsync("Honey Cake", stock: 3);
        await using var subscription = _notifier.Subscribe();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        await _orders.CreateAsync(Request((cake.Id, 3)));

        await foreach (var changes in subscription.ReadAllAsync(TimeSpan.FromSeconds(5), timeout.Token))
        {
            var change = Assert.Single(changes);
            Assert.Equal(new StockLevel(cake.Id, 0, false), change);
            break;
        }
    }

    [Fact]
    public async Task QuietStream_SendsHeartbeats()
    {
        await using var subscription = _notifier.Subscribe();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

        await foreach (var changes in subscription.ReadAllAsync(TimeSpan.FromMilliseconds(50), timeout.Token))
        {
            Assert.Empty(changes);
            break;
        }
    }

    private async Task<MenuItem> AddAsync(string name, int stock)
    {
        var category = await _db.Context.Categories.FirstOrDefaultAsync() ?? await _db.AddCategoryAsync();
        return await _db.AddMenuItemAsync(category, name, 5m, stock: stock);
    }

    private Task<MenuItem> ReadAsync(int id) =>
        _db.Context.MenuItems.AsNoTracking().FirstAsync(m => m.Id == id);

    private static OrderRequest Request(params (int MenuItemId, int Quantity)[] lines) => new()
    {
        CustomerName = "Ana Torres",
        CustomerPhone = "555-0101",
        Items = lines.Select(l => new OrderLineRequest { MenuItemId = l.MenuItemId, Quantity = l.Quantity }).ToList()
    };

    public void Dispose() => _db.Dispose();

    /// <summary>Lets another "customer" buy everything of one item just before our order takes it.</summary>
    private sealed class RaceRepository(MenuItemRepository inner, int contestedId) : Cafebee.Api.Repositories.Interfaces.IMenuItemRepository
    {
        public async Task<bool> TryTakeStockAsync(int id, int quantity, CancellationToken ct = default)
        {
            if (id == contestedId)
            {
                var left = (await inner.GetStockLevelsAsync([id], ct))[0].Stock;
                await inner.TryTakeStockAsync(id, left, ct); // the other customer wins
            }
            return await inner.TryTakeStockAsync(id, quantity, ct);
        }

        public Task ReturnStockAsync(int id, int quantity, CancellationToken ct = default) => inner.ReturnStockAsync(id, quantity, ct);
        public Task<IReadOnlyList<StockLevel>> GetStockLevelsAsync(IEnumerable<int>? ids = null, CancellationToken ct = default) => inner.GetStockLevelsAsync(ids, ct);
        public Task<IReadOnlyList<MenuItem>> GetFilteredAsync(Cafebee.Api.Repositories.Interfaces.MenuItemFilter filter, CancellationToken ct = default) => inner.GetFilteredAsync(filter, ct);
        public Task<MenuItem?> GetWithCategoryAsync(int id, CancellationToken ct = default) => inner.GetWithCategoryAsync(id, ct);
        public Task<IReadOnlyList<MenuItem>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default) => inner.GetByIdsAsync(ids, ct);
        public Task<bool> IsUsedInOrdersAsync(int id, CancellationToken ct = default) => inner.IsUsedInOrdersAsync(id, ct);
        public Task<MenuItem?> GetByIdAsync(int id, CancellationToken ct = default) => inner.GetByIdAsync(id, ct);
        public Task<IReadOnlyList<MenuItem>> GetAllAsync(CancellationToken ct = default) => inner.GetAllAsync(ct);
        public Task<bool> ExistsAsync(int id, CancellationToken ct = default) => inner.ExistsAsync(id, ct);
        public Task AddAsync(MenuItem entity, CancellationToken ct = default) => inner.AddAsync(entity, ct);
        public void Update(MenuItem entity) => inner.Update(entity);
        public void Remove(MenuItem entity) => inner.Remove(entity);
        public Task SaveChangesAsync(CancellationToken ct = default) => inner.SaveChangesAsync(ct);
    }
}
