using Cafebee.Api.DTOs;

namespace Cafebee.Api.Services.Interfaces;

public interface IStatsService
{
    Task<StatsDto> GetAsync(CancellationToken ct = default);
}
