using Cafebee.Api.DTOs;
using Cafebee.Api.Filters;
using Cafebee.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Cafebee.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[AdminOnly]
public class StatsController(IStatsService service) : ControllerBase
{
    /// <summary>Today's numbers for the admin dashboard.</summary>
    [HttpGet]
    public async Task<ActionResult<StatsDto>> Get(CancellationToken ct) => Ok(await service.GetAsync(ct));
}
