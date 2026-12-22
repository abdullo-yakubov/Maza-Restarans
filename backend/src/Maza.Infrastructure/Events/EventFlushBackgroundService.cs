using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Maza.Infrastructure.Events;

public class EventFlushBackgroundService : BackgroundService
{
    private static readonly TimeSpan FlushInterval = TimeSpan.FromSeconds(30);

    private readonly BufferedEventTracker _tracker;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EventFlushBackgroundService> _logger;

    public EventFlushBackgroundService(BufferedEventTracker tracker, IServiceScopeFactory scopeFactory, ILogger<EventFlushBackgroundService> logger)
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
                _logger.LogError(ex, "Failed to flush buffered venue events");
            }
        }
    }

    private async Task FlushAsync(CancellationToken ct)
    {
        var snapshot = _tracker.DrainAll();
        if (snapshot.Count == 0) return;

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<MazaDbContext>();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        foreach (var ((venueId, type), count) in snapshot)
        {
            var row = await db.VenueStatsDaily.FirstOrDefaultAsync(s => s.VenueId == venueId && s.Date == today, ct);
            if (row is null)
            {
                row = new Domain.Cabinet.VenueStatsDaily { VenueId = venueId, Date = today };
                db.VenueStatsDaily.Add(row);
            }

            switch (type)
            {
                case "view": row.Views += count; break;
                case "call": row.Calls += count; break;
                case "route": row.Routes += count; break;
                case "click": row.Clicks += count; break;
            }
        }

        await db.SaveChangesAsync(ct);
    }
}
