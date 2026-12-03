using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Data.Seed;

/// <summary>
/// Fills an empty database with the café's menu and some sample activity,
/// so the site and the admin dashboard have something to show on first run.
/// Photos are free stock images from Unsplash (https://unsplash.com/license).
/// </summary>
public static class DbSeeder
{
    private static string Photo(string id) => MenuAdditions.PhotoUrl(id);

    public static async Task SeedAsync(CafebeeDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        var coffee = new Category { Name = "Coffee", Icon = "coffee", SortOrder = 1, Description = "Espresso drinks and slow brews from our house blend." };
        var tea = new Category { Name = "Tea & Matcha", Icon = "emoji_food_beverage", SortOrder = 2, Description = "Loose-leaf teas, chai and ceremonial-grade matcha." };
        var cold = new Category { Name = "Cold Drinks", Icon = "local_drink", SortOrder = 3, Description = "Iced coffees, smoothies and fresh juices." };
        var breakfast = new Category { Name = "Breakfast", Icon = "egg_alt", SortOrder = 4, Description = "Served all day, made to order." };
        var bakery = new Category { Name = "Bakery", Icon = "bakery_dining", SortOrder = 5, Description = "Baked in-house every morning." };
        var desserts = new Category { Name = "Desserts", Icon = "cake", SortOrder = 6, Description = "Something sweet to go with your coffee." };

        db.Categories.AddRange(coffee, tea, cold, breakfast, bakery, desserts);

        db.MenuItems.AddRange(
            // Coffee
            Item(coffee, "Espresso", 2.50m, "1511920170033-f8396924c348", 5, "A velvety double shot of our house blend: Colombian and Brazilian beans with notes of cocoa and caramel.", vegan: true),
            Item(coffee, "Americano", 3.00m, "1514432324607-a09d9b4aefdd", 10, "Double espresso topped with hot water for a long, smooth cup.", vegan: true),
            Item(coffee, "Cappuccino", 3.80m, "1572442388796-11668a67e53d", 120, "Equal parts espresso, steamed milk and silky foam.", featured: true),
            Item(coffee, "Café Latte", 4.00m, "1570968915860-54d5c301fa9f", 190, "Espresso with plenty of steamed milk and a thin layer of microfoam."),
            Item(coffee, "Flat White", 4.00m, "1517487881594-2787fef5ebf7", 110, "A stronger, creamier latte made with a ristretto double shot."),
            Item(coffee, "Honey Bee Latte", 4.80m, "1541167760496-1628856ab772", 210, "Our signature: espresso, steamed milk, local wildflower honey and a pinch of cinnamon.", featured: true),
            Item(coffee, "V60 Pour Over", 4.50m, "1442512595331-e89e73853f31", 5, "Single-origin beans brewed by hand. Ask the barista about today's coffee.", vegan: true),
            Item(coffee, "Mocha", 4.50m, "1497636577773-f1231844b336", 290, "Espresso, dark chocolate and steamed milk."),

            // Tea & Matcha
            Item(tea, "Matcha Latte", 4.70m, "1515823064-d6e0c04616a7", 180, "Ceremonial-grade Japanese matcha whisked with steamed milk.", featured: true),
            Item(tea, "Chai Tea Latte", 4.30m, "1544787219-7f47ccb76574", 230, "Black tea simmered with cardamom, ginger, cinnamon and clove."),
            Item(tea, "Herbal Infusion", 3.20m, "1576092768241-dec231879fc3", 0, "Chamomile, mint or hibiscus. Caffeine-free.", vegan: true),

            // Cold drinks
            Item(cold, "Iced Caramel Coffee", 4.50m, "1461023058943-07fcbe16d735", 250, "Cold brew over ice with milk and house-made caramel.", featured: true),
            Item(cold, "Iced Lemon Tea", 3.50m, "1556679343-c7306c1976bc", 90, "Black tea shaken with fresh lemon and a little cane sugar.", vegan: true),
            Item(cold, "Cookies & Cream Frappé", 5.50m, "1563805042-7684c019e1cb", 480, "Blended coffee, vanilla ice cream and chocolate cookies, topped with whipped cream."),
            Item(cold, "Fresh Orange Juice", 3.80m, "1600271886742-f049cd451bba", 110, "Squeezed to order from Valencia oranges.", vegan: true),
            Item(cold, "Strawberry Smoothie", 5.00m, "1589733955941-5eeaf752f6dd", 210, "Strawberries, banana, yogurt and a drizzle of honey."),

            // Breakfast
            Item(breakfast, "Sunny Egg Toast", 7.50m, "1525351484163-7529414344d8", 380, "Fried egg on toasted sourdough with smashed avocado and chili flakes."),
            Item(breakfast, "Brioche French Toast", 8.50m, "1484723091739-30a097e8f929", 560, "Thick brioche, banana, blueberries and maple syrup.", featured: true),
            Item(breakfast, "Blueberry Pancakes", 8.00m, "1528207776546-365bb710ee93", 520, "A stack of fluffy pancakes with blueberries, banana and honey."),
            Item(breakfast, "Berry Yogurt Parfait", 6.00m, "1488477181946-6428a0291777", 260, "Greek yogurt, strawberries and house granola."),

            // Bakery
            Item(bakery, "Butter Croissant", 3.20m, "1555507036-ab1f4038808a", 270, "Flaky, golden and made with French butter."),
            Item(bakery, "Seeded Rye Loaf", 6.50m, "1509440159596-0249088772ff", null, "A whole loaf of dark rye with sunflower and flax seeds, to take home.", vegan: true, available: false),
            Item(bakery, "Chocolate Chip Cookies", 2.80m, "1558961363-fa8fdf82db35", 220, "Crisp edges, chewy middle, two kinds of chocolate."),
            Item(bakery, "Sprinkle Donut", 3.00m, "1551024601-bec78aea704b", 300, "Brioche donut with chocolate glaze and rainbow sprinkles."),

            // Desserts
            Item(desserts, "Classic Tiramisu", 6.50m, "1571877227200-a0d98ea607e9", 450, "Ladyfingers soaked in our espresso, layered with mascarpone cream.", featured: true),
            Item(desserts, "Fudge Brownie", 4.00m, "1606313564200-e75d5e30476c", 390, "Dense, fudgy and made with 70% dark chocolate."),
            Item(desserts, "Triple Chocolate Cake", 6.00m, "1578985545062-69928b1d9587", 520, "Chocolate sponge, chocolate ganache, chocolate drip."),
            Item(desserts, "Raspberry Cream Cake", 6.50m, "1565958011703-44f9829ba187", 430, "Light sponge with fresh raspberries and pistachio cream."),
            Item(desserts, "Funfetti Celebration Cake", 6.00m, "1621303837174-89787a7d4729", 480, "Vanilla confetti sponge with strawberry buttercream."),
            Item(desserts, "Chocolate Truffles", 7.00m, "1549007994-cb92caebd54b", 360, "A box of six hand-rolled truffles dusted with cocoa.")
        );

        // Items added later (issue #18). Shared with the AddMoreMenuItems migration for existing databases.
        var categoriesByName = new[] { coffee, tea, cold, breakfast, bakery, desserts }.ToDictionary(c => c.Name);
        db.MenuItems.AddRange(MenuAdditions.Items.Select(a =>
            Item(categoriesByName[a.Category], a.Name, a.Price, a.PhotoId, a.Calories, a.Description,
                 featured: a.Featured, vegan: a.Vegan)));

        // Translations (issue #25).
        foreach (var category in new[] { coffee, tea, cold, breakfast, bakery, desserts })
            if (MenuTranslations.Categories.TryGetValue(category.Name, out var categoryText))
                category.Translations = new(categoryText);
        foreach (var item in db.MenuItems.Local)
            if (MenuTranslations.Items.TryGetValue(item.Name, out var itemText))
                item.Translations = new(itemText);

        // Starting stock (issue #19). Items marked unavailable start with none.
        foreach (var item in db.MenuItems.Local)
            item.Stock = item.IsAvailable ? InitialStock.For(item.Category!.Name, item.Name) : 0;

        db.Reviews.AddRange(
            new Review { AuthorName = "Sofía R.", Rating = 5, IsApproved = true, Comment = "The Honey Bee Latte is my new favourite. Cozy place, friendly staff, and the croissants are still warm in the morning." },
            new Review { AuthorName = "Daniel M.", Rating = 5, IsApproved = true, Comment = "Best flat white in the neighbourhood. I come here to work most mornings and the Wi-Fi never lets me down." },
            new Review { AuthorName = "Valentina P.", Rating = 4, IsApproved = true, Comment = "Lovely brunch. The French toast is huge, so come hungry! It gets busy on weekends, so book a table." },
            new Review { AuthorName = "Tomás G.", Rating = 5, IsApproved = true, Comment = "Ordered ahead on the website and my coffee was ready when I walked in. So easy." },
            new Review { AuthorName = "Camila L.", Rating = 5, IsApproved = true, Comment = "The matcha latte tastes like real matcha, not sugar. And the tiramisu… wow." },
            new Review { AuthorName = "Lucas F.", Rating = 4, IsApproved = false, Comment = "Great coffee, would love more vegan pastries." }
        );

        await db.SaveChangesAsync();
        await SeedActivityAsync(db);
    }

    /// <summary>Sample orders, reservations and messages so the admin dashboard isn't empty.</summary>
    private static async Task SeedActivityAsync(CafebeeDbContext db)
    {
        var menu = await db.MenuItems.ToDictionaryAsync(m => m.Name);

        var order1 = new Order { CustomerName = "Ana Torres", CustomerPhone = "555-0101", Type = OrderType.TakeAway };
        order1.AddItem(menu["Honey Bee Latte"], 2);
        order1.AddItem(menu["Butter Croissant"], 2);

        var order2 = new Order { CustomerName = "Mateo Ruiz", CustomerPhone = "555-0102", Type = OrderType.DineIn, TableNumber = 4 };
        order2.AddItem(menu["Brioche French Toast"], 1);
        order2.AddItem(menu["Cappuccino"], 1);
        order2.ChangeStatus(OrderStatus.Preparing);

        var order3 = new Order { CustomerName = "Lucía Gómez", CustomerPhone = "555-0103", Type = OrderType.TakeAway, Notes = "Oat milk please" };
        order3.AddItem(menu["Matcha Latte"], 1);
        order3.AddItem(menu["Classic Tiramisu"], 1);
        order3.ChangeStatus(OrderStatus.Preparing);
        order3.ChangeStatus(OrderStatus.Ready);
        order3.ChangeStatus(OrderStatus.Completed);

        db.Orders.AddRange(order1, order2, order3);

        var today = DateOnly.FromDateTime(DateTime.Today);
        var r1 = new Reservation { CustomerName = "Isabella Cruz", Email = "isabella@example.com", Phone = "555-0201", Date = today.AddDays(1), Time = new TimeOnly(10, 30), PartySize = 2 };
        var r2 = new Reservation { CustomerName = "Sebastián Díaz", Email = "sebastian@example.com", Phone = "555-0202", Date = today.AddDays(2), Time = new TimeOnly(12, 0), PartySize = 5, Notes = "Birthday brunch" };
        r2.Confirm();
        var r3 = new Reservation { CustomerName = "Emma Vargas", Email = "emma@example.com", Phone = "555-0203", Date = today.AddDays(3), Time = new TimeOnly(9, 0), PartySize = 3 };

        db.Reservations.AddRange(r1, r2, r3);

        db.ContactMessages.AddRange(
            new ContactMessage { Name = "Carlos Méndez", Email = "carlos@example.com", Subject = "Catering for an office meeting", Message = "Hi! Do you deliver coffee and pastries for about 20 people? We'd need it next Friday at 9 am." },
            new ContactMessage { Name = "Paula Soto", Email = "paula@example.com", Subject = "Lost umbrella", Message = "I think I left a yellow umbrella by the window yesterday afternoon.", IsRead = true }
        );

        await db.SaveChangesAsync();
    }

    private static MenuItem Item(Category category, string name, decimal price, string photoId, int? calories,
        string description, bool featured = false, bool vegan = false, bool available = true) => new()
    {
        Category = category,
        Name = name,
        Price = price,
        ImageUrl = Photo(photoId),
        Calories = calories,
        Description = description,
        IsFeatured = featured,
        IsVegan = vegan,
        IsAvailable = available
    };
}
