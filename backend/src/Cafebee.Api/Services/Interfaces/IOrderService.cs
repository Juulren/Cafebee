using Cafebee.Api.DTOs;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Api.Services.Interfaces;

public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> GetAllAsync(OrderStatus? status, CancellationToken ct = default);
    Task<OrderDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<OrderTrackingDto> TrackAsync(string trackingCode, CancellationToken ct = default);
    Task<OrderDto> CreateAsync(OrderRequest request, CancellationToken ct = default);
    Task<OrderDto> UpdateAsync(int id, OrderRequest request, CancellationToken ct = default);
    Task<OrderDto> ChangeStatusAsync(int id, OrderStatus status, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
