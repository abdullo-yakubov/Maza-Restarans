using Maza.Domain.Common;
using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.Bookings;

public class BanquetRequest : AuditableGuidEntity
{
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Occasion { get; set; } = string.Empty; // toy|wedding|jubilee|poman|other
    public int GuestsCount { get; set; }
    public DateOnly EventDate { get; set; }
    public int? BudgetEstimate { get; set; }

    /// <summary>Serialized string[] of needs (stage/musicians/tamada/decor); stored as jsonb. (De)serialized in the repository layer.</summary>
    public string? NeedsJson { get; set; }

    public string Status { get; set; } = "pending"; // pending|confirmed|rejected|cancelled
}
