using Cafebee.Api.DTOs;

namespace Cafebee.Api.Services.Interfaces;

public interface IContactMessageService
{
    Task<IReadOnlyList<ContactMessageDto>> GetAllAsync(CancellationToken ct = default);
    Task<ContactMessageDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ContactMessageDto> CreateAsync(ContactMessageRequest request, CancellationToken ct = default);
    Task<ContactMessageDto> UpdateAsync(int id, ContactMessageUpdateRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
