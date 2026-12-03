using Cafebee.Api.DTOs;
using Cafebee.Api.Filters;
using Cafebee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cafebee.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ContactMessagesController(IContactMessageService service) : ControllerBase
{
    [HttpGet, AdminOnly]
    public async Task<ActionResult<IReadOnlyList<ContactMessageDto>>> GetAll(CancellationToken ct) =>
        Ok(await service.GetAllAsync(ct));

    [HttpGet("{id:int}"), AdminOnly]
    public async Task<ActionResult<ContactMessageDto>> GetById(int id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<ContactMessageDto>> Create(ContactMessageRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}"), AdminOnly]
    public async Task<ActionResult<ContactMessageDto>> Update(int id, ContactMessageUpdateRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:int}"), AdminOnly]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
