namespace Cafebee.Api.Options;

/// <summary>Café rules read from the "Cafe" section of appsettings.json.</summary>
public class CafeOptions
{
    public const string SectionName = "Cafe";

    /// <summary>
    /// The café's time zone (IANA name, e.g. "America/Mexico_City"). Servers usually run on UTC,
    /// so "today" and "is this time in the past" must use the café's clock. Empty = the server's zone.
    /// </summary>
    public string TimeZone { get; set; } = string.Empty;

    public TimeOnly OpensAt { get; set; } = new(8, 0);
    public TimeOnly ClosesAt { get; set; } = new(20, 0);

    /// <summary>Latest time a table can be booked (the kitchen needs time before closing).</summary>
    public TimeOnly LastReservationAt { get; set; } = new(19, 0);

    /// <summary>How many guests the café can seat in one hour.</summary>
    public int MaxGuestsPerHour { get; set; } = 30;

    /// <summary>How far ahead customers can book.</summary>
    public int MaxDaysAhead { get; set; } = 60;
}
