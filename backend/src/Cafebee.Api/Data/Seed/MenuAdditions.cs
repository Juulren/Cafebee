using System.Globalization;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Cafebee.Api.Data.Seed;

/// <summary>
/// The 18 items added to the menu in December 2026 (issue #18).
/// New databases get them from <see cref="DbSeeder"/>; databases that already existed
/// (like the live one on Neon) get them from the AddMoreMenuItems migration.
/// </summary>
public static class MenuAdditions
{
    public record Addition(
        string Category, string Name, decimal Price, string PhotoId, int? Calories,
        string Description, bool Featured = false, bool Vegan = false);

    public static readonly IReadOnlyList<Addition> Items =
    [
        // Coffee
        new("Coffee", "Cortado", 3.50m, "1559496417-e7f25cb247f3", 60, "Equal parts espresso and warm milk, served in a small glass."),
        new("Coffee", "Mexican Hot Chocolate", 4.20m, "1542990253-0d0f5be5f0ed", 320, "Rich dark chocolate with cinnamon and a hint of chili, topped with foam."),

        // Cold drinks
        new("Cold Drinks", "Iced Vanilla Latte", 4.80m, "1517701604599-bb29b565090c", 220, "Espresso over ice with cold milk and house-made vanilla syrup.", Featured: true),
        new("Cold Drinks", "Mint Lemonade", 3.80m, "1621263764928-df1444c5e859", 120, "Fresh lemons, mint leaves and sparkling water.", Vegan: true),
        new("Cold Drinks", "Hibiscus Iced Tea", 3.60m, "1563227812-0ea4c22e6cc8", 80, "Tart hibiscus flowers brewed cold with orange slices.", Vegan: true),
        new("Cold Drinks", "Brown Sugar Bubble Tea", 5.20m, "1525803377221-4f6ccdaa5133", 380, "Black milk tea with chewy tapioca pearls cooked in brown sugar."),

        // Breakfast
        new("Breakfast", "Avocado Toast", 8.00m, "1541519227354-08fa5d50c44d", 420, "Smashed avocado on seeded rye with soft-boiled eggs and lime.", Featured: true),
        new("Breakfast", "Belgian Waffles", 7.50m, "1562376552-0d160a2f238d", 540, "Crisp waffles with fresh blueberries and maple syrup."),
        new("Breakfast", "Ham & Cheese Panini", 7.80m, "1528735602780-2552fd46c7af", 610, "Toasted ciabatta with ham, melted gruyère and dijon mustard."),
        new("Breakfast", "Açaí Bowl", 8.50m, "1494597564530-871f2b93ac55", 390, "Açaí blended with banana, topped with granola, berries and chia seeds.", Vegan: true),
        new("Breakfast", "Garden Buddha Bowl", 9.50m, "1512621776951-a57141f2eefd", 480, "Chickpeas, roasted sweet potato, avocado, greens and tahini dressing.", Vegan: true),

        // Bakery
        new("Bakery", "Cinnamon Roll", 3.80m, "1509365465985-25d11c17e812", 420, "Soft brioche swirled with cinnamon sugar and vanilla glaze."),
        new("Bakery", "French Macarons", 6.50m, "1558326567-98ae2405596b", 280, "Six almond macarons: raspberry, pistachio, lemon, vanilla, rose and chocolate."),

        // Desserts
        new("Desserts", "New York Cheesecake", 6.50m, "1524351199678-941a58a3df50", 470, "Creamy baked cheesecake on a graham cracker crust."),
        new("Desserts", "Lemon Meringue Pie", 6.00m, "1519915028121-7d3463d20b13", 410, "Tangy lemon curd under toasted Italian meringue."),
        new("Desserts", "Honey Cake", 6.80m, "1571115177098-24ec42ed204d", 450, "Our bee-inspired layer cake: honey sponge, whipped cream and wildflower honey.", Featured: true),
        new("Desserts", "Mint Chocolate Cupcake", 3.50m, "1587668178277-295251f900ce", 330, "Dark chocolate cupcake with fresh mint frosting."),
        new("Desserts", "Classic Apple Pie", 5.50m, "1535920527002-b35e96722eb9", 420, "Cinnamon apples under a buttery lattice crust. Ask for it warm."),
    ];

    public static string PhotoUrl(string photoId) =>
        $"https://images.unsplash.com/photo-{photoId}?auto=format&fit=crop&w=800&q=80";

    /// <summary>
    /// Inserts the items into an existing database. Skips items whose name already exists,
    /// and does nothing on an empty database (the seeder fills those).
    /// The SQL works on both SQLite and PostgreSQL.
    /// </summary>
    public static void Insert(MigrationBuilder migrationBuilder)
    {
        foreach (var item in Items)
        {
            migrationBuilder.Sql($"""
                INSERT INTO "MenuItems" ("Name", "Description", "Price", "ImageUrl", "Calories",
                                         "IsAvailable", "IsFeatured", "IsVegan", "CategoryId", "CreatedAt")
                SELECT {Text(item.Name)}, {Text(item.Description)}, {item.Price.ToString(CultureInfo.InvariantCulture)},
                       {Text(PhotoUrl(item.PhotoId))}, {item.Calories?.ToString(CultureInfo.InvariantCulture) ?? "NULL"},
                       TRUE, {Bool(item.Featured)}, {Bool(item.Vegan)}, c."Id", CURRENT_TIMESTAMP
                FROM "Categories" c
                WHERE c."Name" = {Text(item.Category)}
                  AND NOT EXISTS (SELECT 1 FROM "MenuItems" m WHERE m."Name" = {Text(item.Name)});
                """);
        }
    }

    /// <summary>Removes the items again, except ones that already appear in orders.</summary>
    public static void Remove(MigrationBuilder migrationBuilder)
    {
        var names = string.Join(", ", Items.Select(i => Text(i.Name)));
        migrationBuilder.Sql($"""
            DELETE FROM "MenuItems"
            WHERE "Name" IN ({names})
              AND "Id" NOT IN (SELECT "MenuItemId" FROM "OrderItems");
            """);
    }

    private static string Text(string value) => $"'{value.Replace("'", "''")}'";
    private static string Bool(bool value) => value ? "TRUE" : "FALSE";
}
