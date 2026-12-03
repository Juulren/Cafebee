using System.ComponentModel.DataAnnotations;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using Cafebee.Api.DTOs;
using Cafebee.Api.Filters;
using Cafebee.Api.Mappings;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cafebee.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MenuItemsController(IMenuItemService service, IStockNotifier stockNotifier) : ControllerBase
{
    private static readonly TimeSpan Heartbeat = TimeSpan.FromSeconds(20);

    /// <summary>Lists menu items. Filter by category, search text, featured or availability.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> GetAll(
        [FromQuery] int? categoryId, [FromQuery, StringLength(100)] string? search,
        [FromQuery] bool? featured, [FromQuery] bool? available, CancellationToken ct) =>
        Ok(await service.GetAllAsync(new MenuItemFilter(categoryId, search, featured, available), ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MenuItemDto>> GetById(int id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    [HttpPost, AdminOnly]
    public async Task<ActionResult<MenuItemDto>> Create(MenuItemRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}"), AdminOnly]
    public async Task<ActionResult<MenuItemDto>> Update(int id, MenuItemRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    /// <summary>Current stock of every item: [{ id, stock, isAvailable }].</summary>
    [HttpGet("stock")]
    public async Task<ActionResult<IReadOnlyList<StockLevelDto>>> GetStock(CancellationToken ct) =>
        Ok(await service.GetStockAsync(ct));

    /// <summary>
    /// Live stock updates as Server-Sent Events. Sends a "snapshot" with every item first,
    /// then a "stock" event with the items that changed after each sale or restock,
    /// and a "ping" every 20 seconds so the connection stays open.
    /// </summary>
    [HttpGet("stock/stream")]
    [Produces("text/event-stream")]
    public IResult StreamStock(CancellationToken ct)
    {
        Response.Headers["X-Accel-Buffering"] = "no"; // ask proxies not to buffer the stream
        return TypedResults.ServerSentEvents(StockEvents(ct));
    }

    private async IAsyncEnumerable<SseItem<IReadOnlyList<StockLevelDto>>> StockEvents(
        [EnumeratorCancellation] CancellationToken ct)
    {
        // Subscribe before reading the snapshot, so no sale in between is missed.
        await using var subscription = stockNotifier.Subscribe();
        yield return new SseItem<IReadOnlyList<StockLevelDto>>(await service.GetStockAsync(ct), "snapshot");

        await foreach (var changes in subscription.ReadAllAsync(Heartbeat, ct))
        {
            var eventType = changes.Count == 0 ? "ping" : "stock";
            yield return new SseItem<IReadOnlyList<StockLevelDto>>(changes.Select(c => c.ToDto()).ToList(), eventType);
        }
    }

    /// <summary>Sets the stock. Any value above 0 puts the item back on sale.</summary>
    [HttpPatch("{id:int}/stock"), AdminOnly]
    public async Task<ActionResult<MenuItemDto>> Restock(int id, RestockRequest request, CancellationToken ct) =>
        Ok(await service.RestockAsync(id, request.Stock, ct));

    [HttpDelete("{id:int}"), AdminOnly]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
