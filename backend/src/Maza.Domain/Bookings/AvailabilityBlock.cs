using Maza.Domain.Venues;

namespace Maza.Domain.Bookings;

/// <summary>Manager-defined blackout window for table bookings (FR-BOOK-2). Not present in the TZ DB list explicitly; added to support the manager-side availability calendar.</summary>
public class AvailabilityBlock
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public DateOnly BlockedDate { get; set; }
    public TimeOnly? FromTime { get; set; } // null = whole-day block
    public TimeOnly? ToTime { get; set; }
    public string? Reason { get; set; }
}
