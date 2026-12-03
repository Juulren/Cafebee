using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Models;
using Cafebee.Api.Options;
using Cafebee.Api.Repositories;
using Cafebee.Api.Services;
using Cafebee.Tests.Support;
using Microsoft.Extensions.Time.Testing;

namespace Cafebee.Tests.Services;

public class ReservationPolicyTests : IDisposable
{
    // "Now" is fixed at Monday 1 June 2026, 12:00 UTC.
    private static readonly DateTimeOffset Now = new(2026, 6, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Today = DateOnly.FromDateTime(Now.DateTime);

    private readonly TestDatabase _db = new();
    private readonly ReservationPolicy _policy;

    public ReservationPolicyTests()
    {
        var clock = new FakeTimeProvider(Now);
        clock.SetLocalTimeZone(TimeZoneInfo.Utc);
        var options = Microsoft.Extensions.Options.Options.Create(new CafeOptions { MaxGuestsPerHour = 10 });
        _policy = new ReservationPolicy(new ReservationRepository(_db.Context), options, new CafeClock(clock, options));
    }

    [Fact]
    public async Task Booking_TomorrowMorning_IsAllowed()
    {
        await _policy.EnsureCanBookAsync(Request(Today.AddDays(1), new TimeOnly(10, 0)));
    }

    [Fact]
    public async Task Booking_InThePast_IsRejected()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _policy.EnsureCanBookAsync(Request(Today.AddDays(-1), new TimeOnly(10, 0))));
    }

    [Fact]
    public async Task Booking_EarlierToday_IsRejected()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _policy.EnsureCanBookAsync(Request(Today, new TimeOnly(11, 0))));
    }

    [Theory]
    [InlineData(7, 30)]
    [InlineData(19, 30)]
    [InlineData(22, 0)]
    public async Task Booking_OutsideOpeningHours_IsRejected(int hour, int minute)
    {
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _policy.EnsureCanBookAsync(Request(Today.AddDays(1), new TimeOnly(hour, minute))));
        Assert.Contains("08:00 and 19:00", error.Message);
    }

    [Fact]
    public async Task Booking_TooFarAhead_IsRejected()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _policy.EnsureCanBookAsync(Request(Today.AddDays(90), new TimeOnly(10, 0))));
    }

    [Fact]
    public async Task Booking_OverHourlyCapacity_IsRejected()
    {
        var date = Today.AddDays(1);
        var existing = new Reservation { CustomerName = "Group", Email = "g@example.com", Phone = "555", Date = date, Time = new TimeOnly(10, 0), PartySize = 8 };
        _db.Context.Reservations.Add(existing);
        await _db.Context.SaveChangesAsync();

        var error = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            _policy.EnsureCanBookAsync(Request(date, new TimeOnly(10, 30), partySize: 3)));
        Assert.Contains("room for 2", error.Message);

        // A different hour still has room.
        await _policy.EnsureCanBookAsync(Request(date, new TimeOnly(11, 0), partySize: 3));
    }

    [Fact]
    public async Task CancelledBookings_DoNotTakeSeats()
    {
        var date = Today.AddDays(1);
        var cancelled = new Reservation { CustomerName = "Group", Email = "g@example.com", Phone = "555", Date = date, Time = new TimeOnly(10, 0), PartySize = 10 };
        cancelled.Cancel();
        _db.Context.Reservations.Add(cancelled);
        await _db.Context.SaveChangesAsync();

        await _policy.EnsureCanBookAsync(Request(date, new TimeOnly(10, 0), partySize: 10));
    }

    private static ReservationRequest Request(DateOnly date, TimeOnly time, int partySize = 2) => new()
    {
        CustomerName = "Ana", Email = "ana@example.com", Phone = "555-0101",
        Date = date, Time = time, PartySize = partySize
    };

    public void Dispose() => _db.Dispose();
}
