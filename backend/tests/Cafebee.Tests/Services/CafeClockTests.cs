using Cafebee.Api.Options;
using Cafebee.Api.Services;
using Microsoft.Extensions.Time.Testing;

namespace Cafebee.Tests.Services;

public class CafeClockTests
{
    [Fact]
    public void UsesTheCafeTimeZone_NotTheServers()
    {
        // 03:30 UTC on 2 Dec is still 1 Dec, 21:30 in Mexico City (UTC-6).
        var server = new FakeTimeProvider(new DateTimeOffset(2026, 12, 2, 3, 30, 0, TimeSpan.Zero));
        server.SetLocalTimeZone(TimeZoneInfo.Utc);
        var options = Microsoft.Extensions.Options.Options.Create(new CafeOptions { TimeZone = "America/Mexico_City" });

        var cafe = new CafeClock(server, options);

        Assert.Equal(new DateOnly(2026, 12, 1), cafe.Today);
        Assert.Equal(new DateTime(2026, 12, 1, 21, 30, 0), cafe.Now);
        Assert.Equal(new DateTime(2026, 12, 1, 6, 0, 0), cafe.StartOfTodayUtc);
    }
}
