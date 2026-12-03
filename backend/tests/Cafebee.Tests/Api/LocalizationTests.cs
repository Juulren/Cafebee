using System.Net;
using System.Net.Http.Json;
using Cafebee.Api.DTOs;
using Cafebee.Tests.Support;

namespace Cafebee.Tests.Api;

public class LocalizationTests(CafebeeApiFactory factory) : IClassFixture<CafebeeApiFactory>
{
    private HttpClient Client(string language)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(language);
        return client;
    }

    [Theory]
    [InlineData("es", "Capuchino", "Café")]
    [InlineData("pt", "Cappuccino", "Café")]
    [InlineData("fr", "Cappuccino", "Café")]
    [InlineData("en", "Cappuccino", "Coffee")]
    public async Task Menu_ComesBackInTheRequestedLanguage(string language, string cappuccino, string coffee)
    {
        var items = await Client(language).GetFromJsonAsync<List<MenuItemDto>>("/api/menuitems?search=cappuccino", TestJson.Options);

        var item = Assert.Single(items!);
        Assert.Equal(cappuccino, item.Name);
        Assert.Equal(coffee, item.CategoryName);
    }

    [Fact]
    public async Task UnsupportedLanguage_FallsBackToEnglish()
    {
        var items = await Client("de-DE").GetFromJsonAsync<List<MenuItemDto>>("/api/menuitems?search=honey%20cake", TestJson.Options);

        Assert.Equal("Honey Cake", Assert.Single(items!).Name);
    }

    [Fact]
    public async Task StaffGetEveryLanguage_ForEditing()
    {
        var items = await Client("es").GetFromJsonAsync<List<MenuItemDto>>("/api/menuitems?search=honey%20cake", TestJson.Options);

        var translations = Assert.Single(items!).Translations;
        Assert.Equal("Honey Cake", translations["en"].Name);
        Assert.Equal("Pastel de miel", translations["es"].Name);
        Assert.Equal("Gâteau au miel", translations["fr"].Name);
    }

    [Fact]
    public async Task BusinessRuleErrors_AreTranslated()
    {
        var soldOut = (await Client("en").GetFromJsonAsync<List<MenuItemDto>>("/api/menuitems?search=seeded%20rye%20loaf", TestJson.Options))!.Single();

        var response = await Client("es").PostAsJsonAsync("/api/orders",
            new { customerName = "Ana", customerPhone = "555-0101", items = new[] { new { menuItemId = soldOut.Id, quantity = 1 } } });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("agotado", body);
        Assert.Contains("Pan de centeno con semillas", body);
    }

    [Fact]
    public async Task Responses_SayWhichLanguageTheyAreIn()
    {
        var response = await Client("fr").GetAsync("/api/categories");

        Assert.Equal("fr", response.Content.Headers.ContentLanguage.Single());
    }
}
