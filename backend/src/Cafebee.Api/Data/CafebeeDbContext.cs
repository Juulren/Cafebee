using Cafebee.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Data;

/// <summary>
/// The app's database. Used with SQLite on a developer's PC.
/// <see cref="PostgresCafebeeDbContext"/> is the same model on PostgreSQL (production), with its own migrations.
/// </summary>
public class CafebeeDbContext : DbContext
{
    public CafebeeDbContext(DbContextOptions<CafebeeDbContext> options) : base(options) { }

    /// <summary>Lets provider-specific subclasses pass their own options type.</summary>
    protected CafebeeDbContext(DbContextOptions options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Each entity has its own IEntityTypeConfiguration class in Data/Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CafebeeDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // SQLite doesn't keep DateTime.Kind. Everything is saved in UTC, so mark it as UTC when read back
        // (otherwise the JSON loses its "Z" and browsers show the wrong local time).
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<UtcDateTimeConverter>();
    }

    private sealed class UtcDateTimeConverter() : Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
        v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        StampTimestamps();
        return base.SaveChanges();
    }

    private void StampTimestamps()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = now;
            else if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = now;
        }
    }
}
