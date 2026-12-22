using Maza.Domain.Common;
using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.Bookings;

public class Booking : AuditableGuidEntity
{
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public DateOnly BookingDate { get; set; }
    public TimeOnly BookingTime { get; set; }
    public int GuestsCount { get; set; }
    public string Status { get; set; } = "pending"; // pending|confirmed|seated|completed|cancelled|no_show
    public int? PrepaymentAmount { get; set; }
    public Guid? PaymentId { get; set; }
    public Payment? Payment { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }
    public string? CancellationReason { get; set; }
    public DateTimeOffset? Reminder2hSentAt { get; set; }
    public DateTimeOffset? Reminder30mSentAt { get; set; }
}
