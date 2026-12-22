using System.Threading.Channels;
using Maza.Application.Common;
using Microsoft.Extensions.Logging;

namespace Maza.Infrastructure.Events;

public record AnalyticsEventRecord(string EventType, string SessionId, Guid? UserId, Guid? VenueId, string? Metadata, DateTimeOffset CreatedAt);

// Bounded channel so a traffic burst can't grow memory unbounded; once full, new events are
// dropped rather than blocking the request thread — analytics must never add latency to the
// request path it's instrumenting. EventFlushBackgroundService drains and bulk-inserts this.
public class QueuedAnalyticsTracker : IAnalyticsTracker
{
    private readonly Channel<AnalyticsEventRecord> _channel = Channel.CreateBounded<AnalyticsEventRecord>(
        new BoundedChannelOptions(10_000)
        {
            FullMode = BoundedChannelFullMode.DropWrite,
            SingleReader = true,
            SingleWriter = false,
        });

    private readonly ILogger<QueuedAnalyticsTracker> _logger;

    public QueuedAnalyticsTracker(ILogger<QueuedAnalyticsTracker> logger)
    {
        _logger = logger;
    }

    public ChannelReader<AnalyticsEventRecord> Reader => _channel.Reader;

    public void Track(string eventType, string sessionId, Guid? userId = null, Guid? venueId = null, string? metadata = null)
    {
        if (!AnalyticsEventTypes.All.Contains(eventType) || string.IsNullOrWhiteSpace(sessionId))
        {
            return;
        }

        var record = new AnalyticsEventRecord(eventType, sessionId, userId, venueId, metadata, DateTimeOffset.UtcNow);
        if (!_channel.Writer.TryWrite(record))
        {
            _logger.LogWarning("Analytics event queue full, dropping {EventType} event", eventType);
        }
    }
}
