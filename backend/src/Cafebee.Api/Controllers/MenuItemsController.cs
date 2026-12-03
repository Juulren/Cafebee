using Cafebee.Api.DTOs;
using Cafebee.Api.Filters;
using Cafebee.Api.Repositories.Interfaces;
using Cafebee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cafebee.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MenuItemsController(IMenuItemService service) : ControllerBase
{
    /// <summary>Lists menu items. Filter by category, search text, featured or availability.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MenuItemDto>>> GetAll(
        [FromQuery] int? categoryId, [FromQuery] string? search,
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

    [HttpDelete("{id:int}"), AdminOnly]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
