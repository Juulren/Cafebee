using System.ComponentModel.DataAnnotations;

namespace Cafebee.Api.DTOs;

public record ContactMessageDto(int Id, string Name, string Email, string Subject, string Message, bool IsRead, DateTime CreatedAt);

public record ContactMessageRequest
{
    [Required, StringLength(80, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(120)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 3)]
    public string Subject { get; init; } = string.Empty;

    [Required, StringLength(2000, MinimumLength = 10)]
    public string Message { get; init; } = string.Empty;
}

public record ContactMessageUpdateRequest
{
    public bool IsRead { get; init; }
}
