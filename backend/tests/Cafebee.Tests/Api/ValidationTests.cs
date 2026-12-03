using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Cafebee.Tests.Support;

namespace Cafebee.Tests.Api;

/// <summary>The API must reject bad input on its own, even if someone skips the website.</summary>
public class ValidationTests(CafebeeApiFactory factory) : IClassFixture<CafebeeApiFactory>
{
    private static object Order(string name = "Ana Torres", string phone = "555-0101", string? notes = null) =>
        new { customerName = name, customerPhone = phone, notes, items = new[] { new { menuItemId = 1, quantity = 1 } } };

    private static object Booking(string name = "Ana Torres", string email = "ana@example.com", string phone = "+52 55 1234 5678",
        string? date = null, string? time = "10:00", int partySize = 2) =>
        new { customerName = name, email, phone, date = date ?? DateTime.Today.AddDays(2).ToString("yyyy-MM-dd"), time, partySize };

    private async Task<(HttpStatusCode Status, Dictionary<string, string[]> Errors)> PostAsync(string url, object body, string language = "en")
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd(language);
        var response = await client.PostAsJsonAsync(url, body);
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        var json = await response.Content.ReadAsStringAsync();
        if (json.StartsWith('{'))
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.TryGetProperty("errors", out var e))
                foreach (var p in e.EnumerateObject())
                    errors[p.Name] = p.Value.EnumerateArray().Select(v => v.GetString()!).ToArray();
        }
        return (response.StatusCode, errors);
    }

    [Theory]
    [InlineData("Ana123")]          // digits
    [InlineData("<script>")]        // symbols
    [InlineData("   ")]             // only spaces
    [InlineData("A")]               // too short
    public async Task Orders_RejectBadNames(string name)
    {
        var (status, errors) = await PostAsync("/api/orders", Order(name: name));

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(errors.ContainsKey("CustomerName"));
    }

    [Theory]
    [InlineData("José O'Neill-Peña")]
    [InlineData("Ana M. Torres")]
    [InlineData("Zoë Ångström")]
    public async Task Orders_AcceptRealNames(string name)
    {
        var (status, _) = await PostAsync("/api/orders", Order(name: name));

        Assert.Equal(HttpStatusCode.Created, status);
    }

    [Theory]
    [InlineData("abc-defg")]          // letters
    [InlineData("12345")]             // too few digits
    [InlineData("1234567890123456")]  // too many digits
    [InlineData("555#0101")]          // symbols
    public async Task Orders_RejectBadPhones(string phone)
    {
        var (status, errors) = await PostAsync("/api/orders", Order(phone: phone));

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(errors.ContainsKey("CustomerPhone"));
    }

    [Fact]
    public async Task Orders_RejectTooLongNotes()
    {
        var (status, errors) = await PostAsync("/api/orders", Order(notes: new string('x', 301)));

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(errors.ContainsKey("Notes"));
    }

    [Theory]
    [InlineData("ana@example")]   // no domain ending
    [InlineData("ana.example.com")]
    [InlineData("ana@ex ample.com")]
    public async Task Bookings_RejectBadEmails(string email)
    {
        var (status, errors) = await PostAsync("/api/reservations", Booking(email: email));

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(errors.ContainsKey("Email"));
    }

    [Fact]
    public async Task Bookings_RequireADateAndTime()
    {
        var (status, errors) = await PostAsync("/api/reservations",
            new { customerName = "Ana Torres", email = "ana@example.com", phone = "555-0101", partySize = 2 });

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(errors.ContainsKey("Date"));
        Assert.True(errors.ContainsKey("Time"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task Bookings_RejectPartySizeOutOfRange(int guests)
    {
        var (status, errors) = await PostAsync("/api/reservations", Booking(partySize: guests));

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(errors.ContainsKey("PartySize"));
    }

    [Fact]
    public async Task Reviews_RejectWhitespaceOnlyComments()
    {
        var (status, errors) = await PostAsync("/api/reviews", new { authorName = "Ana", rating = 5, comment = "                " });

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.True(errors.ContainsKey("Comment"));
    }

    [Fact]
    public async Task FieldErrors_AreTranslated()
    {
        var (_, errors) = await PostAsync("/api/orders", Order(phone: "abc"), language: "es");

        Assert.Contains("teléfono", errors["CustomerPhone"][0]);
    }

    [Fact]
    public async Task MenuSearch_HasALengthLimit()
    {
        var response = await factory.CreateClient().GetAsync("/api/menuitems?search=" + new string('a', 101));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("ftp://example.com/photo.jpg", 5.0, "ImageUrl")]
    [InlineData("javascript:alert(1)", 5.0, "ImageUrl")]
    [InlineData("https://example.com/photo.jpg", 5.555, "Price")]
    public async Task MenuItems_RejectBadUrlsAndPrices(string imageUrl, double price, string field)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Admin-Key", CafebeeApiFactory.AdminKey);

        var response = await client.PostAsJsonAsync("/api/menuitems",
            new { name = "Test Latte", description = "", price, imageUrl, stock = 5, categoryId = 1 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(field, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task MenuItems_RejectOverlongOrUnknownTranslations()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Admin-Key", CafebeeApiFactory.AdminKey);

        var response = await client.PostAsJsonAsync("/api/menuitems", new
        {
            name = "Test Latte", description = "", price = 4.5, imageUrl = "https://example.com/latte.jpg", stock = 5, categoryId = 1,
            translations = new Dictionary<string, object>
            {
                ["es"] = new { name = new string('x', 81), description = "" },
                ["de"] = new { name = "Milchkaffee", description = "" },
            }
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Translations.es", body);
        Assert.Contains("Translations.de", body);
    }

    [Theory]
    [InlineData("Coffee Cup")]   // uppercase and space
    [InlineData("cake!")]
    public async Task Categories_RejectBadIconNames(string icon)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Admin-Key", CafebeeApiFactory.AdminKey);

        var response = await client.PostAsJsonAsync("/api/categories", new { name = "Seasonal", icon, sortOrder = 9 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Icon", await response.Content.ReadAsStringAsync());
    }

    // .NET's own checks ([Required], [Range]…) and request-reading errors speak the visitor's language too.

    [Theory]
    [InlineData("en", "This field is required.", "Enter a value from 1 to 20.")]
    [InlineData("es", "Este campo es obligatorio.", "Escribe un valor del 1 al 20.")]
    [InlineData("fr", "Ce champ est obligatoire.", "Saisissez une valeur de 1 à 20.")]
    public async Task BuiltInChecks_AreTranslated(string language, string required, string range)
    {
        var order = new { customerName = "Ana Torres", customerPhone = (string?)null, items = new[] { new { menuItemId = 1, quantity = 99 } } };

        var (status, errors) = await PostAsync("/api/orders", order, language);

        Assert.Equal(HttpStatusCode.BadRequest, status);
        Assert.Equal(required, Assert.Single(errors["CustomerPhone"]));
        Assert.Equal(range, Assert.Single(errors["Items[0].Quantity"]));
    }

    [Fact]
    public async Task OrderLines_NeedARealMenuItem()
    {
        var order = new { customerName = "Ana Torres", customerPhone = "555-0101", items = new[] { new { menuItemId = 0, quantity = 1 } } };

        var (_, errors) = await PostAsync("/api/orders", order, "es");

        Assert.Equal("Elige un producto del menú.", Assert.Single(errors["Items[0].MenuItemId"]));
    }

    [Theory]
    [InlineData("""{"customerName":"Ana","partySize":"lots"}""")]   // text where a number goes
    [InlineData("""{"customerName": """)]                          // broken JSON
    [InlineData("""{"type":"Teleport"}""")]                          // unknown option
    public async Task UnreadableRequests_GetAPlainTranslatedMessage(string json)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.AcceptLanguage.ParseAdd("es");

        var response = await client.PostAsync(json.Contains("type") ? "/api/orders" : "/api/reservations",
            new StringContent(json, System.Text.Encoding.UTF8, "application/json"));
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Escribe un valor válido.", body);
        Assert.Contains("Revisa los datos marcados.", body);              // the error title
        Assert.DoesNotContain("Cafebee.Api", body);                       // no internal type names
        Assert.DoesNotContain("LineNumber", body);                        // no parser details
        Assert.DoesNotContain("\"request\"", body);                       // no "request is required" echo
    }
}
