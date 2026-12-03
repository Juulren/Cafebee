using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Cafebee.Api.Models;
using Cafebee.Api.Services.Interfaces;

namespace Cafebee.Api.Services;

/// <summary>
/// In-memory pub/sub: one channel per connected browser. Registered as a singleton.
/// Fine for one server instance (Render's free plan). Several instances would need a shared bus.
/// </summary>
public sealed class StockNotifier : IStockNotifier
{
    private readonly ConcurrentDictionary<Guid, Channel<IReadOnlyList<StockLevel>>> _subscribers = new();

    public int SubscriberCount => _subscribers.Count;

    public void Publish(IReadOnlyList<StockLevel> changes)
    {
        if (changes.Count == 0) return;
        foreach (var channel in _subscribers.Values)
            channel.Writer.TryWrite(changes);
    }

    public IStockSubscription Subscribe()
    {
        var id = Guid.NewGuid();
        var channel = Channel.CreateBounded<IReadOnlyList<StockLevel>>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.DropOldest, // a slow browser never blocks sales
            SingleReader = true
        });
        _subscribers[id] = channel;
        return new Subscription(channel.Reader, () => _subscribers.TryRemove(id, out _));
    }

    private sealed class Subscription(ChannelReader<IReadOnlyList<StockLevel>> reader, Action unsubscribe)
        : IStockSubscription
    {
        public async IAsyncEnumerable<IReadOnlyList<StockLevel>> ReadAllAsync(
            TimeSpan heartbeat, [EnumeratorCancellation] CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                if (!await WaitForDataAsync(heartbeat, ct))
                {
                    yield return []; // heartbeat
                    continue;
                }
                while (reader.TryRead(out var changes))
                    yield return changes;
            }
        }

        /// <summary>True when data is waiting, false when the heartbeat interval passed.</summary>
        private async Task<bool> WaitForDataAsync(TimeSpan heartbeat, CancellationToken ct)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(heartbeat);
            try
            {
                return await reader.WaitToReadAsync(timeout.Token);
            }
            catch (OperationCanceledException) when (!ct.IsCancellationRequested)
            {
                return false;
            }
        }

        public ValueTask DisposeAsync()
        {
            unsubscribe();
            return ValueTask.CompletedTask;
        }
    }
}
