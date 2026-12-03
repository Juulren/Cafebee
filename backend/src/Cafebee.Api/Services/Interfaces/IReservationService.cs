using Cafebee.Api.DTOs;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Api.Services.Interfaces;

public interface IReservationService
{
    Task<IReadOnlyList<ReservationDto>> GetAllAsync(DateOnly? date, ReservationStatus? status, CancellationToken ct = default);
    Task<ReservationDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ReservationLookupDto> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<ReservationDto> CreateAsync(ReservationRequest request, CancellationToken ct = default);
    Task<ReservationDto> UpdateAsync(int id, ReservationRequest request, CancellationToken ct = default);
    Task<ReservationDto> ChangeStatusAsync(int id, ReservationStatus status, CancellationToken ct = default);
    Task<ReservationLookupDto> CancelByCodeAsync(string code, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
