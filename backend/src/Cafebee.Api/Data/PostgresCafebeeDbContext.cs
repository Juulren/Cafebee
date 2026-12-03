using Cafebee.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cafebee.Api.Data;

/// <summary>
/// The same model as <see cref="CafebeeDbContext"/>, on PostgreSQL (Neon in production).
/// It's a separate type so EF Core keeps a separate set of migrations in Data/Migrations/Postgres.
/// Repositories and services still only see <see cref="CafebeeDbContext"/>.
/// </summary>
public class PostgresCafebeeDbContext(DbContextOptions<PostgresCafebeeDbContext> options) : CafebeeDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // PostgreSQL column names are case-sensitive, so the column must be quoted in raw SQL.
        modelBuilder.Entity<Review>()
            .ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "\"Rating\" BETWEEN 1 AND 5"));
    }
}

/// <summary>Used only by `dotnet ef` to create PostgreSQL migrations. It never connects.</summary>
public class PostgresCafebeeDbContextFactory : IDesignTimeDbContextFactory<PostgresCafebeeDbContext>
{
    public PostgresCafebeeDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<PostgresCafebeeDbContext>()
            .UseNpgsql("Host=localhost;Database=cafebee_design;Username=postgres;Password=postgres")
            .Options;
        return new PostgresCafebeeDbContext(options);
    }
}
