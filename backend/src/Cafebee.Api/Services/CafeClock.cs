using Cafebee.Api.Options;
using Cafebee.Api.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace Cafebee.Api.Services;

public class CafeClock : ICafeClock
{
    private readonly TimeProvider _clock;
    private readonly TimeZoneInfo _zone;

    public CafeClock(TimeProvider clock, IOptions<CafeOptions> options)
    {
        _clock = clock;
        var id = options.Value.TimeZone;
        _zone = string.IsNullOrWhiteSpace(id) ? clock.LocalTimeZone : TimeZoneInfo.FindSystemTimeZoneById(id);
    }

    public DateTime Now => TimeZoneInfo.ConvertTime(_clock.GetUtcNow(), _zone).DateTime;

    public DateOnly Today => DateOnly.FromDateTime(Now);

    public DateTime StartOfTodayUtc =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(Now.Date, DateTimeKind.Unspecified), _zone);
}
