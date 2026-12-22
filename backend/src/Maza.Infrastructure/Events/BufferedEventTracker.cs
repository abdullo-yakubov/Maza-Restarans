using System.Collections.Concurrent;
using Maza.Application.Common;

namespace Maza.Infrastructure.Events;

// In-memory counters flushed periodically by EventFlushBackgroundService, so the hot path
// (public venue views, call/route clicks) never blocks on a DB write. A process restart loses
// whatever hasn't been flushed yet — acceptable for view/click analytics, not for anything billable.
public class BufferedEventTracker : IEventTracker
{
    private readonly ConcurrentDictionary<(Guid VenueId, string Type), int> _counters = new();

    public void Track(Guid venueId, string type)
    {
        _counters.AddOrUpdate((venueId, type), 1, (_, count) => count + 1);
    }

    public IReadOnlyDictionary<(Guid VenueId, string Type), int> DrainAll()
    {
        var snapshot = new Dictionary<(Guid VenueId, string Type), int>();
        foreach (var key in _counters.Keys.ToArray())
        {
            if (_counters.TryRemove(key, out var value))
            {
                snapshot[key] = value;
            }
        }
        return snapshot;
    }
}
