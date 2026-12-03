using Cafebee.Api.DTOs;
using Cafebee.Api.Filters;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cafebee.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReservationsController(IReservationService service) : ControllerBase
{
    [HttpGet, AdminOnly]
    public async Task<ActionResult<IReadOnlyList<ReservationDto>>> GetAll(
        [FromQuery] DateOnly? date, [FromQuery] ReservationStatus? status, CancellationToken ct) =>
        Ok(await service.GetAllAsync(date, status, ct));

    [HttpGet("{id:int}"), AdminOnly]
    public async Task<ActionResult<ReservationDto>> GetById(int id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    /// <summary>Lets a customer look up their booking with its code.</summary>
    [HttpGet("code/{code}")]
    public async Task<ActionResult<ReservationLookupDto>> GetByCode(string code, CancellationToken ct) =>
        Ok(await service.GetByCodeAsync(code, ct));

    [HttpPost]
    public async Task<ActionResult<ReservationDto>> Create(ReservationRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}"), AdminOnly]
    public async Task<ActionResult<ReservationDto>> Update(int id, ReservationRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    [HttpPatch("{id:int}/status"), AdminOnly]
    public async Task<ActionResult<ReservationDto>> ChangeStatus(int id, ReservationStatusRequest request, CancellationToken ct) =>
        Ok(await service.ChangeStatusAsync(id, request.Status, ct));

    /// <summary>Lets a customer cancel their own booking with its code.</summary>
    [HttpPatch("code/{code}/cancel")]
    public async Task<ActionResult<ReservationLookupDto>> CancelByCode(string code, CancellationToken ct) =>
        Ok(await service.CancelByCodeAsync(code, ct));

    [HttpDelete("{id:int}"), AdminOnly]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
