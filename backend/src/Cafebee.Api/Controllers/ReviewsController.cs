using Cafebee.Api.DTOs;
using Cafebee.Api.Filters;
using Cafebee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cafebee.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReviewsController(IReviewService service) : ControllerBase
{
    /// <summary>Approved reviews, newest first.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> GetApproved(CancellationToken ct) =>
        Ok(await service.GetApprovedAsync(ct));

    [HttpGet("summary")]
    public async Task<ActionResult<ReviewSummaryDto>> GetSummary(CancellationToken ct) =>
        Ok(await service.GetSummaryAsync(ct));

    /// <summary>All reviews, including the ones waiting for approval.</summary>
    [HttpGet("all"), AdminOnly]
    public async Task<ActionResult<IReadOnlyList<ReviewDto>>> GetAll(CancellationToken ct) =>
        Ok(await service.GetAllAsync(ct));

    [HttpGet("{id:int}"), AdminOnly]
    public async Task<ActionResult<ReviewDto>> GetById(int id, CancellationToken ct) =>
        Ok(await service.GetByIdAsync(id, ct));

    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create(CreateReviewRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}"), AdminOnly]
    public async Task<ActionResult<ReviewDto>> Update(int id, UpdateReviewRequest request, CancellationToken ct) =>
        Ok(await service.UpdateAsync(id, request, ct));

    [HttpDelete("{id:int}"), AdminOnly]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return NoContent();
    }
}
