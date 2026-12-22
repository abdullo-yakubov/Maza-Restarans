using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.UserActions;

public class Favorite
{
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
