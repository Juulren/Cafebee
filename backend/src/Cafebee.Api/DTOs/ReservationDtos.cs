using Cafebee.Api.Localization;
using Cafebee.Api.Validation;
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

public record ReservationRequest : IValidatableObject
{
    [Required, PersonName]
    public string CustomerName { get; init; } = string.Empty;

    [Required, StrictEmail]
    public string Email { get; init; } = string.Empty;

    [Required, PhoneNumber]
    public string Phone { get; init; } = string.Empty;

    /// <summary>Nullable so a missing date is an error, not 0001-01-01.</summary>
    [Required]
    public DateOnly? Date { get; init; }

    [Required]
    public TimeOnly? Time { get; init; }

    public int PartySize { get; init; } = 2;

    [TrimmedLength(0, 300)]
    public string? Notes { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PartySize is < 1 or > 12)
            yield return new ValidationResult(
                Messages.Get("We take bookings for 1 to 12 guests. For bigger groups, please contact us."), [nameof(PartySize)]);
    }
}

public record ReservationStatusRequest
{
    [Required, EnumDataType(typeof(ReservationStatus))]
    public ReservationStatus Status { get; init; }
}
