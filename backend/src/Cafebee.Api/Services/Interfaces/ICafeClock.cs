namespace Cafebee.Api.Services.Interfaces;

/// <summary>The current date and time at the café, whatever time zone the server runs in.</summary>
public interface ICafeClock
{
    DateTime Now { get; }
    DateOnly Today { get; }

    /// <summary>Midnight today at the café, in UTC (for filtering timestamps stored in UTC).</summary>
    DateTime StartOfTodayUtc { get; }
}
