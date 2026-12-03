using System.Net;
using System.Net.Http.Json;
using Cafebee.Api.DTOs;
using Cafebee.Tests.Support;

namespace Cafebee.Tests.Api;

public class ApiEndpointTests(CafebeeApiFactory factory) : IClassFixture<CafebeeApiFactory>
{
    [Fact]
    public async Task Menu_IsSeeded_AndPublic()
    {
        var client = factory.CreateClient();

        var items = await client.GetFromJsonAsync<List<MenuItemDto>>("/api/menuitems");

        Assert.NotNull(items);
        Assert.True(items.Count >= 48, $"Expected the full menu of 48 items, got {items.Count}.");
        Assert.Contains(items, i => i.Name == "Honey Cake");
    }

    [Theory]
    [InlineData("/api/orders")]
    [InlineData("/api/reservations")]
    [InlineData("/api/contactmessages")]
    [InlineData("/api/reviews/all")]
    [InlineData("/api/stats")]
    public async Task StaffEndpoints_WithoutKey_Return401(string url)
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task StaffEndpoints_WithKey_Return200()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Admin-Key", CafebeeApiFactory.AdminKey);

        var response = await client.GetAsync("/api/stats");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UnknownMenuItem_Returns404ProblemDetails()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/menuitems/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task PlaceOrder_ThenTrackIt()
    {
        var client = factory.CreateClient();
        var request = new { customerName = "Ana Torres", customerPhone = "555-0101", items = new[] { new { menuItemId = 1, quantity = 2 } } };

        var created = await client.PostAsJsonAsync("/api/orders", request);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var order = await created.Content.ReadFromJsonAsync<OrderDto>(TestJson.Options);

        var tracked = await client.GetFromJsonAsync<OrderTrackingDto>($"/api/orders/track/{order!.TrackingCode}", TestJson.Options);
        Assert.Equal(order.Total, tracked!.Total);
    }

    [Fact]
    public async Task InvalidReview_Returns400WithFieldErrors()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/reviews", new { authorName = "A", rating = 9, comment = "short" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Rating", body);
    }
}
