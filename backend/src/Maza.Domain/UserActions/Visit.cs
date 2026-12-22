using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.UserActions;

public class Visit
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public DateTimeOffset VisitedAt { get; set; }
    public bool Verified { get; set; }
}
