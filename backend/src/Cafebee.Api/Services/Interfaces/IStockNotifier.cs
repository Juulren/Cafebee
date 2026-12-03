using Cafebee.Api.Models;

namespace Cafebee.Api.Services.Interfaces;

/// <summary>
/// Tells every connected browser when stock changes (used by the live stock stream).
/// </summary>
public interface IStockNotifier
{
    void Publish(IReadOnlyList<StockLevel> changes);

    /// <summary>Starts listening right away. Dispose it when the browser disconnects.</summary>
    IStockSubscription Subscribe();
}

public interface IStockSubscription : IAsyncDisposable
{
    /// <summary>
    /// Yields each batch of changes as it happens. If nothing happens for <paramref name="heartbeat"/>,
    /// yields an empty batch so the connection stays open through proxies.
    /// </summary>
    IAsyncEnumerable<IReadOnlyList<StockLevel>> ReadAllAsync(TimeSpan heartbeat, CancellationToken ct);
}
