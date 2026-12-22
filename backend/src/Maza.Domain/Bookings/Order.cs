using Maza.Domain.Common;
using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.Bookings;

public class Order : AuditableGuidEntity
{
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Type { get; set; } = "delivery"; // delivery|pickup

    /// <summary>Serialized {name,phone,address?,note?} of the recipient; stored as jsonb. Recipient may differ from the payer (e.g. labor migrant paying for delivery to relatives).</summary>
    public string RecipientInfoJson { get; set; } = "{}";

    public int Total { get; set; }
    public string Status { get; set; } = "pending"; // pending|paid|preparing|ready|delivering|completed|cancelled
    public Guid? PaymentId { get; set; }
    public Payment? Payment { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
