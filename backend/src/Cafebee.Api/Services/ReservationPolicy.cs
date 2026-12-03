using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Options;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace Cafebee.Api.Services;

public class ReservationPolicy(
    IReservationRepository reservations,
    IOptions<CafeOptions> options,
    TimeProvider clock) : IReservationPolicy
{
    private readonly CafeOptions _cafe = options.Value;

    public async Task EnsureCanBookAsync(ReservationRequest request, int? existingReservationId = null, CancellationToken ct = default)
    {
        var now = clock.GetLocalNow().DateTime;
        var today = DateOnly.FromDateTime(now);

        if (request.Date < today || (request.Date == today && request.Time <= TimeOnly.FromDateTime(now)))
            throw new BusinessRuleException("That time has already passed. Please choose a time in the future.");

        if (request.Date > today.AddDays(_cafe.MaxDaysAhead))
            throw new BusinessRuleException($"Bookings open {_cafe.MaxDaysAhead} days ahead.");

        if (request.Time < _cafe.OpensAt || request.Time > _cafe.LastReservationAt)
            throw new BusinessRuleException(
                $"We take bookings between {_cafe.OpensAt:HH\\:mm} and {_cafe.LastReservationAt:HH\\:mm}.");

        var booked = await reservations.CountGuestsInHourAsync(request.Date, request.Time.Hour, existingReservationId, ct);
        if (booked + request.PartySize > _cafe.MaxGuestsPerHour)
        {
            var left = Math.Max(0, _cafe.MaxGuestsPerHour - booked);
            throw new BusinessRuleException(left == 0
                ? "We're fully booked at that time. Please try another hour."
                : $"We only have room for {left} more guests at that time. Please try another hour.");
        }
    }
}
