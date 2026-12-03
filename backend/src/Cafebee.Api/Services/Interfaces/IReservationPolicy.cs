using Cafebee.Api.DTOs;

namespace Cafebee.Api.Services.Interfaces;

/// <summary>
/// Decides whether a booking is allowed (opening hours, dates, capacity).
/// Kept separate from the service so the rules can change or be tested on their own.
/// </summary>
public interface IReservationPolicy
{
    Task EnsureCanBookAsync(ReservationRequest request, int? existingReservationId = null, CancellationToken ct = default);
}
