using Cafebee.Api.Models;

namespace Cafebee.Api.Repositories.Interfaces;

/// <summary>Read operations shared by every entity.</summary>
public interface IReadRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
}

/// <summary>Write operations shared by every entity.</summary>
public interface IWriteRepository<T> where T : BaseEntity
{
    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
    Task SaveChangesAsync(CancellationToken ct = default);
}

/// <summary>Full CRUD repository. Split into read and write parts (Interface Segregation).</summary>
public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : BaseEntity;
