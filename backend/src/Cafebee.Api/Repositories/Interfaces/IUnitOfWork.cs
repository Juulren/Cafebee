namespace Cafebee.Api.Repositories.Interfaces;

/// <summary>
/// Runs several repository calls as one database transaction: all of them happen, or none.
/// </summary>
public interface IUnitOfWork
{
    Task<T> InTransactionAsync<T>(Func<Task<T>> work, CancellationToken ct = default);
}
