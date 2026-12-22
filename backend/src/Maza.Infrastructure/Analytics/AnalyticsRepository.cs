using System.Data;
using Maza.Application.Analytics;
using Maza.Application.Common;
using Maza.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using NpgsqlTypes;

namespace Maza.Infrastructure.Analytics;

public class AnalyticsRepository : IAnalyticsRepository
{
    private readonly MazaDbContext _db;

    public AnalyticsRepository(MazaDbContext db)
    {
        _db = db;
    }

    // Funnel correctness requires per-session step ordering (did the user view *after*
    // searching?), which isn't expressible as a simple LINQ GroupBy — so this runs as one
    // hand-written CTE query instead of N round trips, using the (event_type, created_at)
    // and (session_id, created_at) indexes for the initial scan and grouping.
    public async Task<FunnelResultDto> GetFunnelAsync(IReadOnlyList<string> steps, DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        if (steps.Count == 0)
        {
            return new FunnelResultDto(from, to, Array.Empty<FunnelStepDto>());
        }

        var fromOffset = new DateTimeOffset(from.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var toOffset = new DateTimeOffset(to.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero);

        var caseColumns = string.Join(",\n", steps.Select((_, i) => $"    MAX(CASE WHEN event_type = @p{i} THEN first_at END) AS t{i}"));

        var conditions = new List<string>();
        var countColumns = new List<string>();
        for (var i = 0; i < steps.Count; i++)
        {
            conditions.Add(i == 0 ? "t0 IS NOT NULL" : $"t{i} IS NOT NULL AND t{i} >= t{i - 1}");
            countColumns.Add($"    COUNT(*) FILTER (WHERE {string.Join(" AND ", conditions)}) AS step{i}_count");
        }

        var sql = $@"
WITH first_times AS (
    SELECT session_id, event_type, MIN(created_at) AS first_at
    FROM analytics_events
    WHERE created_at >= @from AND created_at <= @to AND event_type = ANY(@steps)
    GROUP BY session_id, event_type
),
pivoted AS (
    SELECT session_id,
{caseColumns}
    FROM first_times
    GROUP BY session_id
)
SELECT
{string.Join(",\n", countColumns)}
FROM pivoted;";

        var connection = (NpgsqlConnection)_db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync(ct);
        }

        try
        {
            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("from", fromOffset);
            command.Parameters.AddWithValue("to", toOffset);
            command.Parameters.Add(new NpgsqlParameter("steps", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = steps.ToArray() });
            for (var i = 0; i < steps.Count; i++)
            {
                command.Parameters.AddWithValue($"p{i}", steps[i]);
            }

            var counts = new long[steps.Count];
            await using var reader = await command.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
            {
                for (var i = 0; i < steps.Count; i++)
                {
                    counts[i] = reader.IsDBNull(i) ? 0 : reader.GetInt64(i);
                }
            }

            var result = new List<FunnelStepDto>(steps.Count);
            for (var i = 0; i < steps.Count; i++)
            {
                var convFromPrevious = i == 0 ? 1.0 : (counts[i - 1] == 0 ? 0.0 : (double)counts[i] / counts[i - 1]);
                var convFromFirst = counts[0] == 0 ? 0.0 : (double)counts[i] / counts[0];
                result.Add(new FunnelStepDto(steps[i], (int)counts[i], Math.Round(convFromPrevious, 4), Math.Round(convFromFirst, 4)));
            }

            return new FunnelResultDto(from, to, result);
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }

    public async Task<AnalyticsOverviewDto> GetOverviewAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var fromOffset = new DateTimeOffset(from.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var toOffset = new DateTimeOffset(to.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero);

        var baseQuery = _db.AnalyticsEvents.AsNoTracking().Where(e => e.CreatedAt >= fromOffset && e.CreatedAt <= toOffset);

        var totalsByType = await baseQuery
            .GroupBy(e => e.EventType)
            .Select(g => new EventCountDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var dailyRaw = await baseQuery
            .GroupBy(e => new { Date = e.CreatedAt.Date, e.EventType })
            .Select(g => new { g.Key.Date, g.Key.EventType, Count = g.Count() })
            .OrderBy(x => x.Date)
            .ToListAsync(ct);
        var dailySeries = dailyRaw
            .Select(x => new DailyEventCountDto(DateOnly.FromDateTime(x.Date), x.EventType, x.Count))
            .ToList();

        var topByViews = await GetTopVenuesAsync(baseQuery, AnalyticsEventTypes.View, ct);
        var topByBookings = await GetTopVenuesAsync(baseQuery, AnalyticsEventTypes.Booking, ct);

        return new AnalyticsOverviewDto(from, to, totalsByType, dailySeries, topByViews, topByBookings);
    }

    private async Task<IReadOnlyList<TopVenueEventDto>> GetTopVenuesAsync(
        IQueryable<Domain.Analytics.AnalyticsEvent> baseQuery, string eventType, CancellationToken ct)
    {
        return await baseQuery
            .Where(e => e.EventType == eventType && e.VenueId != null)
            .GroupBy(e => e.VenueId)
            .Select(g => new { VenueId = g.Key!.Value, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5)
            .Join(_db.Venues, x => x.VenueId, v => v.Id, (x, v) => new TopVenueEventDto(v.Id, v.Name, x.Count))
            .ToListAsync(ct);
    }
}
