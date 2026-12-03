using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Mappings;
using Cafebee.Api.Models;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

public class ReservationService(IReservationRepository reservations, IReservationPolicy policy) : IReservationService
{
    public async Task<IReadOnlyList<ReservationDto>> GetAllAsync(DateOnly? date, ReservationStatus? status, CancellationToken ct = default)
    {
        var list = await reservations.GetFilteredAsync(date, status, ct);
        return list.Select(r => r.ToDto()).ToList();
    }

    public async Task<ReservationDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await FindAsync(id, ct)).ToDto();

    public async Task<ReservationLookupDto> GetByCodeAsync(string code, CancellationToken ct = default) =>
        (await FindByCodeAsync(code, ct)).ToLookupDto();

    public async Task<ReservationDto> CreateAsync(ReservationRequest request, CancellationToken ct = default)
    {
        await policy.EnsureCanBookAsync(request, null, ct);

        var reservation = new Reservation();
        reservation.Apply(request);
        await reservations.AddAsync(reservation, ct);
        await reservations.SaveChangesAsync(ct);
        return reservation.ToDto();
    }

    public async Task<ReservationDto> UpdateAsync(int id, ReservationRequest request, CancellationToken ct = default)
    {
        var reservation = await FindAsync(id, ct);
        if (reservation.Date != request.Date || reservation.Time != request.Time || reservation.PartySize != request.PartySize)
            await policy.EnsureCanBookAsync(request, id, ct);

        reservation.Apply(request);
        await reservations.SaveChangesAsync(ct);
        return reservation.ToDto();
    }

    public async Task<ReservationDto> ChangeStatusAsync(int id, ReservationStatus status, CancellationToken ct = default)
    {
        var reservation = await FindAsync(id, ct);
        reservation.ChangeStatus(status);
        await reservations.SaveChangesAsync(ct);
        return reservation.ToDto();
    }

    public async Task<ReservationLookupDto> CancelByCodeAsync(string code, CancellationToken ct = default)
    {
        var reservation = await FindByCodeAsync(code, ct);
        reservation.Cancel();
        await reservations.SaveChangesAsync(ct);
        return reservation.ToLookupDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var reservation = await FindAsync(id, ct);
        reservations.Remove(reservation);
        await reservations.SaveChangesAsync(ct);
    }

    private async Task<Reservation> FindAsync(int id, CancellationToken ct) =>
        await reservations.GetByIdAsync(id, ct) ?? throw new NotFoundException("Reservation", id);

    private async Task<Reservation> FindByCodeAsync(string code, CancellationToken ct) =>
        await reservations.GetByCodeAsync(code.Trim(), ct) ?? throw new NotFoundException("Reservation", code);
}
