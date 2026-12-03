using Cafebee.Api.Data;
using Cafebee.Api.Data.Seed;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Extensions;

public static class DatabaseExtensions
{
    /// <summary>
    /// Registers the SQLite DbContext. A relative database path is resolved against the
    /// project folder, so the same cafebee.db is used no matter where `dotnet run` is started.
    /// </summary>
    public static IServiceCollection AddCafebeeDatabase(this IServiceCollection services,
        IConfiguration configuration, IWebHostEnvironment environment)
    {
        var connectionString = configuration.GetConnectionString("Cafebee")
            ?? throw new InvalidOperationException("Connection string 'Cafebee' is missing.");

        var builder = new SqliteConnectionStringBuilder(connectionString);
        if (builder.DataSource != ":memory:" && !Path.IsPathRooted(builder.DataSource))
            builder.DataSource = Path.Combine(environment.ContentRootPath, builder.DataSource);

        services.AddDbContext<CafebeeDbContext>(options => options.UseSqlite(builder.ToString()));
        return services;
    }

    /// <summary>Applies pending migrations and seeds an empty database.</summary>
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CafebeeDbContext>();
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db);
    }
}
