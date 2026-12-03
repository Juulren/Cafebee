using Microsoft.EntityFrameworkCore.Migrations;

namespace Cafebee.Api.Data.Seed;

/// <summary>
/// Starting stock for each item (issue #19). Used by the seeder for new databases and by the
/// AddStock migration for databases that already have a menu.
/// </summary>
public static class InitialStock
{
    /// <summary>Portions a normal day starts with, per category.</summary>
    public static readonly IReadOnlyDictionary<string, int> ByCategory = new Dictionary<string, int>
    {
        ["Coffee"] = 60,
        ["Tea & Matcha"] = 40,
        ["Cold Drinks"] = 35,
        ["Breakfast"] = 20,
        ["Bakery"] = 15,
        ["Desserts"] = 10,
    };

    /// <summary>Items that start lower (bakes in small batches, or already sold out).</summary>
    public static readonly IReadOnlyDictionary<string, int> ByItem = new Dictionary<string, int>
    {
        ["Seeded Rye Loaf"] = 0,
        ["Lemon Meringue Pie"] = 3,
        ["Honey Cake"] = 4,
        ["Chocolate Truffles"] = 5,
        ["French Macarons"] = 6,
        ["Cinnamon Roll"] = 8,
        ["Classic Tiramisu"] = 8,
    };

    public static int For(string category, string item) =>
        ByItem.TryGetValue(item, out var stock) ? stock : ByCategory.GetValueOrDefault(category, 20);

    /// <summary>Sets starting stock on an existing database. Works on SQLite and PostgreSQL.</summary>
    public static void Apply(MigrationBuilder migrationBuilder)
    {
        foreach (var (category, stock) in ByCategory)
        {
            migrationBuilder.Sql($"""
                UPDATE "MenuItems" SET "Stock" = {stock}
                WHERE "CategoryId" IN (SELECT "Id" FROM "Categories" WHERE "Name" = {Text(category)});
                """);
        }
        foreach (var (item, stock) in ByItem)
            migrationBuilder.Sql($"""UPDATE "MenuItems" SET "Stock" = {stock} WHERE "Name" = {Text(item)};""");

        // Items that were already marked sold out start with nothing; anything at 0 is unavailable.
        migrationBuilder.Sql("""UPDATE "MenuItems" SET "Stock" = 0 WHERE "IsAvailable" = FALSE;""");
        migrationBuilder.Sql("""UPDATE "MenuItems" SET "IsAvailable" = FALSE WHERE "Stock" = 0;""");
    }

    private static string Text(string value) => $"'{value.Replace("'", "''")}'";
}
