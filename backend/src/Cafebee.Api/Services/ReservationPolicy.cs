using Cafebee.Api.Localization;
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
    ICafeClock clock) : IReservationPolicy
{
    private readonly CafeOptions _cafe = options.Value;

    public async Task EnsureCanBookAsync(ReservationRequest request, int? existingReservationId = null, CancellationToken ct = default)
    {
        var now = clock.Now;
        var today = clock.Today;

        // [Required] has already rejected requests without a date or time.
        var date = request.Date!.Value;
        var time = request.Time!.Value;

        if (date < today || (date == today && time <= TimeOnly.FromDateTime(now)))
            throw new BusinessRuleException(Messages.Get("That time has already passed. Please choose a time in the future."));

        if (date > today.AddDays(_cafe.MaxDaysAhead))
            throw new BusinessRuleException(Messages.Get("Bookings open {0} days ahead.", _cafe.MaxDaysAhead));

        if (time < _cafe.OpensAt || time > _cafe.LastReservationAt)
            throw new BusinessRuleException(Messages.Get("We take bookings between {0} and {1}.",
                _cafe.OpensAt.ToString("HH:mm"), _cafe.LastReservationAt.ToString("HH:mm")));

        var booked = await reservations.CountGuestsInHourAsync(date, time.Hour, existingReservationId, ct);
        if (booked + request.PartySize > _cafe.MaxGuestsPerHour)
        {
            var left = Math.Max(0, _cafe.MaxGuestsPerHour - booked);
            throw new BusinessRuleException(left == 0
                ? Messages.Get("We're fully booked at that time. Please try another hour.")
                : Messages.Get("We only have room for {0} more guests at that time. Please try another hour.", left));
        }
    }
}
