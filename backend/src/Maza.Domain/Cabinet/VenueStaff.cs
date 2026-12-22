using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.Cabinet;

/// <summary>Additional staff (beyond Venue.OwnerId) granted manage-cabinet access to a venue — see ТЗ section 4.7 venue_staff.</summary>
public class VenueStaff
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Role { get; set; } = "manager"; // owner|manager
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
