using Cafebee.Api.Exceptions;
using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Tests.Domain;

public class OrderTests
{
    private static MenuItem Item(int id, decimal price, bool available = true) =>
        new() { Id = id, Name = $"Item {id}", Price = price, IsAvailable = available, Stock = 100 };

    [Fact]
    public void AddItem_ComputesTotalFromUnitPricesAndQuantities()
    {
        var order = new Order();

        order.AddItem(Item(1, 4.80m), 2);
        order.AddItem(Item(2, 3.20m), 1);

        Assert.Equal(12.80m, order.Total);
        Assert.Equal(2, order.Items.Count);
    }

    [Fact]
    public void AddItem_SameItemTwice_MergesIntoOneLine()
    {
        var order = new Order();
        var latte = Item(1, 4m);

        order.AddItem(latte, 1);
        order.AddItem(latte, 2);

        var line = Assert.Single(order.Items);
        Assert.Equal(3, line.Quantity);
        Assert.Equal(12m, order.Total);
    }

    [Fact]
    public void AddItem_SoldOutItem_IsRejected()
    {
        var order = new Order();

        var error = Assert.Throws<BusinessRuleException>(() => order.AddItem(Item(1, 3m, available: false), 1));
        Assert.Contains("sold out", error.Message);
    }

    [Fact]
    public void AddItem_MoreThanStock_IsRejected()
    {
        var cake = new MenuItem { Id = 1, Name = "Honey Cake", Price = 6.8m, IsAvailable = true, Stock = 2 };
        var order = new Order();
        order.AddItem(cake, 2);

        var error = Assert.Throws<BusinessRuleException>(() => order.AddItem(cake, 1));
        Assert.Contains("Only 2", error.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(21)]
    public void AddItem_QuantityOutOfRange_IsRejected(int quantity)
    {
        Assert.Throws<BusinessRuleException>(() => new Order().AddItem(Item(1, 3m), quantity));
    }

    [Fact]
    public void ChangeStatus_FollowsTheKitchenWorkflow()
    {
        var order = new Order();

        order.ChangeStatus(OrderStatus.Preparing);
        order.ChangeStatus(OrderStatus.Ready);
        order.ChangeStatus(OrderStatus.Completed);

        Assert.Equal(OrderStatus.Completed, order.Status);
    }

    [Theory]
    [InlineData(OrderStatus.Pending, OrderStatus.Completed)]
    [InlineData(OrderStatus.Pending, OrderStatus.Ready)]
    [InlineData(OrderStatus.Ready, OrderStatus.Cancelled)]
    public void ChangeStatus_SkippingOrGoingBack_IsRejected(OrderStatus from, OrderStatus to)
    {
        var order = OrderIn(from);

        Assert.Throws<BusinessRuleException>(() => order.ChangeStatus(to));
    }

    [Theory]
    [InlineData(OrderStatus.Completed)]
    [InlineData(OrderStatus.Cancelled)]
    public void ChangeStatus_FinishedOrders_CannotMove(OrderStatus finished)
    {
        var order = OrderIn(finished);

        foreach (var next in Enum.GetValues<OrderStatus>().Where(s => s != finished))
            Assert.Throws<BusinessRuleException>(() => order.ChangeStatus(next));
    }

    private static Order OrderIn(OrderStatus status)
    {
        var order = new Order();
        var path = status switch
        {
            OrderStatus.Preparing => new[] { OrderStatus.Preparing },
            OrderStatus.Ready => [OrderStatus.Preparing, OrderStatus.Ready],
            OrderStatus.Completed => [OrderStatus.Preparing, OrderStatus.Ready, OrderStatus.Completed],
            OrderStatus.Cancelled => [OrderStatus.Cancelled],
            _ => []
        };
        foreach (var step in path) order.ChangeStatus(step);
        return order;
    }
}
