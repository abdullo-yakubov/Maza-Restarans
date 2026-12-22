using System.Threading.Channels;
using Maza.Application.Common;

namespace Maza.Infrastructure.Reviews;

// In-process Channel + BackgroundService instead of Hangfire/Redis-backed queue: simpler to run
// locally, no extra infra. Trade-off accepted: a restart drops queued recalculations, but ratings
// are cheap to recompute in bulk later, so losing a few in-flight jobs is not a correctness issue.
public class ChannelRatingRecalcQueue : IRatingRecalcQueue
{
    private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>();

    public ChannelReader<Guid> Reader => _channel.Reader;

    public void Enqueue(Guid venueId)
    {
        _channel.Writer.TryWrite(venueId);
    }
}
