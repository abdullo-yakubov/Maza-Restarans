using Maza.Domain.Identity;
using Maza.Domain.Venues;

namespace Maza.Domain.Catalog;

public class DishRating
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public long DishId { get; set; }
    public Dish? Dish { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public short Rating { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
