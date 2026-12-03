using Cafebee.Api.Data;
using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Cafebee.Api.Repositories;

public class ReservationRepository(CafebeeDbContext context) : Repository<Reservation>(context), IReservationRepository
{
    public async Task<IReadOnlyList<Reservation>> GetFilteredAsync(DateOnly? date, ReservationStatus? status, CancellationToken ct = default)
    {
        var query = Set.AsNoTracking().AsQueryable();
        if (date is { } d)
            query = query.Where(r => r.Date == d);
        if (status is { } s)
            query = query.Where(r => r.Status == s);
        return await query.OrderBy(r => r.Date).ThenBy(r => r.Time).ToListAsync(ct);
    }

    public Task<Reservation?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        Set.FirstOrDefaultAsync(r => r.Code == code.ToUpper(), ct);

    public async Task<int> CountGuestsInHourAsync(DateOnly date, int hour, int? excludeId = null, CancellationToken ct = default)
    {
        var from = new TimeOnly(hour, 0);
        var to = hour == 23 ? TimeOnly.MaxValue : new TimeOnly(hour + 1, 0);
        return await Set
            .Where(r => r.Date == date && r.Time >= from && r.Time < to
                        && r.Status != ReservationStatus.Cancelled && r.Id != excludeId)
            .SumAsync(r => r.PartySize, ct);
    }
}
