namespace Maza.Domain.Analytics;

// Append-only event log for product/funnel analytics. Deliberately not an AuditableGuidEntity:
// these rows are never updated or soft-deleted, and a bigint identity PK is far cheaper to index
// at the volume this table accumulates than a Guid PK would be.
public class AnalyticsEvent
{
    public long Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public Guid? VenueId { get; set; }
    public string? Metadata { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
