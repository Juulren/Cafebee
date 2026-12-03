using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Api.Repositories.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<IReadOnlyList<Order>> GetAllWithItemsAsync(OrderStatus? status = null, CancellationToken ct = default);
    Task<Order?> GetWithItemsAsync(int id, CancellationToken ct = default);
    Task<Order?> GetByTrackingCodeAsync(string code, CancellationToken ct = default);
}
