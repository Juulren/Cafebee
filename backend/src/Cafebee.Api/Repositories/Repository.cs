using Cafebee.Api.Data;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Repositories;

/// <summary>
/// Generic EF Core repository. Specific repositories inherit from it and only add
/// the queries they need (Open/Closed: extend without modifying this class).
/// </summary>
public class Repository<T>(CafebeeDbContext context) : IRepository<T> where T : BaseEntity
{
    protected readonly CafebeeDbContext Context = context;
    protected DbSet<T> Set => Context.Set<T>();

    public virtual Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(e => e.Id == id, ct);

    public virtual async Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default) =>
        await Set.AsNoTracking().OrderByDescending(e => e.CreatedAt).ToListAsync(ct);

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default) =>
        Set.AnyAsync(e => e.Id == id, ct);

    public async Task AddAsync(T entity, CancellationToken ct = default) =>
        await Set.AddAsync(entity, ct);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);

    public Task SaveChangesAsync(CancellationToken ct = default) => Context.SaveChangesAsync(ct);
}
