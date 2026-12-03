using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Api.Repositories.Interfaces;

public interface IReservationRepository : IRepository<Reservation>
{
    Task<IReadOnlyList<Reservation>> GetFilteredAsync(DateOnly? date, ReservationStatus? status, CancellationToken ct = default);
    Task<Reservation?> GetByCodeAsync(string code, CancellationToken ct = default);

    /// <summary>Guests already booked (not cancelled) in the same hour on the given day.</summary>
    Task<int> CountGuestsInHourAsync(DateOnly date, int hour, int? excludeId = null, CancellationToken ct = default);
}
