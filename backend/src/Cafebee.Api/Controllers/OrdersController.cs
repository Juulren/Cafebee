using Cafebee.Api.DTOs;
using Cafebee.Api.Filters;
using Cafebee.Api.Models.Enums;
using Cafebee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cafebee.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController(IOrderService service) : ControllerBase
{
    [HttpGet, AdminOnly]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAll([FromQuery] OrderStatus? status, CancellationToken ct) =>
        Ok(await service.GetAllAsync(status, ct));

    [HttpGet("{id:int}"), AdminOnly]
    public async Task<ActionResult<OrderDto>> GetById(int id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    /// <summary>Lets a customer follow their order with the tracking code they received.</summary>
    [HttpGet("track/{code}")]
    public async Task<ActionResult<OrderTrackingDto>> Track(string code, CancellationToken ct) =>
        Ok(await service.TrackAsync(code, ct));

    /// <summary>Places an order. Prices are taken from the menu, not from the request.</summary>
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(OrderRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}"), AdminOnly]
    public async Task<ActionResult<OrderDto>> Update(int id, OrderRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    [HttpPatch("{id:int}/status"), AdminOnly]
    public async Task<ActionResult<OrderDto>> ChangeStatus(int id, OrderStatusRequest request, CancellationToken ct) =>
        Ok(await service.ChangeStatusAsync(id, request.Status, ct));

    [HttpDelete("{id:int}"), AdminOnly]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
