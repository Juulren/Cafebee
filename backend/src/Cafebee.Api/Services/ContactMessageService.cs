using Cafebee.Api.DTOs;
using Cafebee.Api.Exceptions;
using Cafebee.Api.Mappings;
using Cafebee.Api.Models;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

public class ContactMessageService(IRepository<ContactMessage> messages) : IContactMessageService
{
    public async Task<IReadOnlyList<ContactMessageDto>> GetAllAsync(CancellationToken ct = default) =>
        (await messages.GetAllAsync(ct)).Select(m => m.ToDto()).ToList();

    public async Task<ContactMessageDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        (await FindAsync(id, ct)).ToDto();

    public async Task<ContactMessageDto> CreateAsync(ContactMessageRequest request, CancellationToken ct = default)
    {
        var message = new ContactMessage
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim()
        };
        await messages.AddAsync(message, ct);
        await messages.SaveChangesAsync(ct);
        return message.ToDto();
    }

    public async Task<ContactMessageDto> UpdateAsync(int id, ContactMessageUpdateRequest request, CancellationToken ct = default)
    {
        var message = await FindAsync(id, ct);
        message.IsRead = request.IsRead;
        await messages.SaveChangesAsync(ct);
        return message.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var message = await FindAsync(id, ct);
        messages.Remove(message);
        await messages.SaveChangesAsync(ct);
    }

    private async Task<ContactMessage> FindAsync(int id, CancellationToken ct) =>
        await messages.GetByIdAsync(id, ct) ?? throw new NotFoundException("Message", id);
}
