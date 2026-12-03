using Cafebee.Api.Data;
using Cafebee.Api.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Tests.Support;

/// <summary>A fresh in-memory SQLite database per test. Disposed at the end of the test.</summary>
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection;
    public CafebeeDbContext Context { get; }

    public TestDatabase()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<CafebeeDbContext>().UseSqlite(_connection).Options;
        Context = new CafebeeDbContext(options);
        Context.Database.EnsureCreated();
    }

    public async Task<Category> AddCategoryAsync(string name = "Coffee")
    {
        var category = new Category { Name = name, Icon = "coffee" };
        Context.Categories.Add(category);
        await Context.SaveChangesAsync();
        return category;
    }

    public async Task<MenuItem> AddMenuItemAsync(Category category, string name, decimal price, bool available = true, int stock = 50)
    {
        var item = new MenuItem
        {
            Name = name, Price = price, CategoryId = category.Id, IsAvailable = available, Stock = available ? stock : 0,
            ImageUrl = "https://example.com/photo.jpg"
        };
        Context.MenuItems.Add(item);
        await Context.SaveChangesAsync();
        return item;
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
