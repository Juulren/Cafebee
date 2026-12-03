using Cafebee.Api.Models;

namespace Cafebee.Api.Repositories.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IReadOnlyList<(Category Category, int ItemCount)>> GetAllWithItemCountAsync(CancellationToken ct = default);
    Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken ct = default);
    Task<bool> HasMenuItemsAsync(int id, CancellationToken ct = default);
}
