using System.ComponentModel.DataAnnotations;
using Cafebee.Api.Models.Enums;

namespace Cafebee.Api.DTOs;

public record ReservationDto(
    int Id,
    string Code,
    string CustomerName,
    string Email,
    string Phone,
    DateOnly Date,
    TimeOnly Time,
    int PartySize,
    string? Notes,
    ReservationStatus Status,
    DateTime CreatedAt);

/// <summary>What a customer sees when looking up a booking by its code.</summary>
public record ReservationLookupDto(
    string Code,
    string CustomerName,
    DateOnly Date,
    TimeOnly Time,
    int PartySize,
    ReservationStatus Status);

public record ReservationRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string CustomerName { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; init; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string Phone { get; init; } = string.Empty;

    [Required]
    public DateOnly Date { get; init; }

    [Required]
    public TimeOnly Time { get; init; }

    [Range(1, 12, ErrorMessage = "We take bookings for 1 to 12 guests. For bigger groups, please contact us.")]
    public int PartySize { get; init; } = 2;

    [StringLength(300)]
    public string? Notes { get; init; }
}

public record ReservationStatusRequest
{
    [Required, EnumDataType(typeof(ReservationStatus))]
    public ReservationStatus Status { get; init; }
}
