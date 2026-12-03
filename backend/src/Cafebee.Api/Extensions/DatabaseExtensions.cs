using Cafebee.Api.Data;
using Cafebee.Api.Data.Seed;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Extensions;

public static class DatabaseExtensions
{
    /// <summary>
    /// Registers the database. The connection string decides which one:
    /// a SQLite file on a developer's PC, or PostgreSQL (Neon) in production.
    /// Everything else in the app only depends on <see cref="CafebeeDbContext"/>.
    /// </summary>
    public static IServiceCollection AddCafebeeDatabase(this IServiceCollection services,
        IConfiguration configuration, IWebHostEnvironment environment)
    {
        var configured = configuration.GetConnectionString("Cafebee")
            ?? throw new InvalidOperationException("Connection string 'Cafebee' is missing.");

        var (provider, connectionString) = DatabaseConnection.Resolve(configured);

        if (provider == DatabaseProvider.Postgres)
        {
            services.AddDbContext<CafebeeDbContext, PostgresCafebeeDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql =>
                    // Neon's free database sleeps when idle; retry while it wakes up.
                    npgsql.EnableRetryOnFailure(maxRetryCount: 5)));
            return services;
        }

        // A relative SQLite path is resolved against the project folder,
        // so the same cafebee.db is used no matter where `dotnet run` is started.
        var sqlite = new SqliteConnectionStringBuilder(connectionString);
        if (sqlite.DataSource != ":memory:" && !Path.IsPathRooted(sqlite.DataSource))
            sqlite.DataSource = Path.Combine(environment.ContentRootPath, sqlite.DataSource);

        services.AddDbContext<CafebeeDbContext>(options => options.UseSqlite(sqlite.ToString()));
        return services;
    }

    /// <summary>Applies pending migrations and seeds an empty database.</summary>
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CafebeeDbContext>();
        app.Logger.LogInformation("Using {Provider} database", db.Database.ProviderName);
        await db.Database.MigrateAsync();
        await DbSeeder.SeedAsync(db);
    }
}
