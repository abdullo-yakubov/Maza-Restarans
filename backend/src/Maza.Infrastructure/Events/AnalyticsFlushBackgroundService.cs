using Maza.Domain.Analytics;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Maza.Infrastructure.Events;

// Mirrors EventFlushBackgroundService's batching approach: the hot path only enqueues in memory,
// this drains the queue periodically and writes in chunks so a busy period costs one SaveChanges
// per chunk instead of one per request.
public class AnalyticsFlushBackgroundService : BackgroundService
{
    private const int BatchSize = 500;
    private static readonly TimeSpan FlushInterval = TimeSpan.FromSeconds(5);

    private readonly QueuedAnalyticsTracker _tracker;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AnalyticsFlushBackgroundService> _logger;

    public AnalyticsFlushBackgroundService(QueuedAnalyticsTracker tracker, IServiceScopeFactory scopeFactory, ILogger<AnalyticsFlushBackgroundService> logger)
    {
        _tracker = tracker;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(FlushInterval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await FlushAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to flush buffered analytics events");
            }
        }
    }

    private async Task FlushAsync(CancellationToken ct)
    {
        var buffer = new List<AnalyticsEventRecord>(BatchSize);

        while (_tracker.Reader.TryRead(out var record))
        {
            buffer.Add(record);
            if (buffer.Count >= BatchSize)
            {
                await InsertBatchAsync(buffer, ct);
                buffer.Clear();
            }
        }

        if (buffer.Count > 0)
        {
            await InsertBatchAsync(buffer, ct);
        }
    }

    private async Task InsertBatchAsync(List<AnalyticsEventRecord> buffer, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();

        db.AnalyticsEvents.AddRange(buffer.Select(r => new AnalyticsEvent
        {
            EventType = r.EventType,
            SessionId = r.SessionId,
            UserId = r.UserId,
            VenueId = r.VenueId,
            Metadata = r.Metadata,
            CreatedAt = r.CreatedAt,
        }));

        await db.SaveChangesAsync(ct);
    }
}
