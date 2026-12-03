using Cafebee.Api.Validation;
using System.ComponentModel.DataAnnotations;

namespace Cafebee.Api.DTOs;

public record ContactMessageDto(int Id, string Name, string Email, string Subject, string Message, bool IsRead, DateTime CreatedAt);

public record ContactMessageRequest
{
    [Required, PersonName]
    public string Name { get; init; } = string.Empty;

    [Required, StrictEmail]
    public string Email { get; init; } = string.Empty;

    [Required, TrimmedLength(3, 120)]
    public string Subject { get; init; } = string.Empty;

    [Required, TrimmedLength(10, 2000)]
    public string Message { get; init; } = string.Empty;
}

public record ContactMessageUpdateRequest
{
    public bool IsRead { get; init; }
}
