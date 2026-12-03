using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cafebee.Api.Data;

/// <summary>
/// Used only by `dotnet ef` to create SQLite migrations for <see cref="CafebeeDbContext"/>.
/// Without it, EF would reuse the PostgreSQL factory (it also fits the base type) and
/// attach new "SQLite" migrations to the PostgreSQL context by mistake.
/// </summary>
public class SqliteCafebeeDbContextFactory : IDesignTimeDbContextFactory<CafebeeDbContext>
{
    public CafebeeDbContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<CafebeeDbContext>().UseSqlite("Data Source=cafebee.db").Options);
}
