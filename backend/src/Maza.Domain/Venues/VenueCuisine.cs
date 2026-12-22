using Maza.Domain.Catalog;

namespace Maza.Domain.Venues;

public class VenueCuisine
{
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public long CuisineId { get; set; }
    public Cuisine? Cuisine { get; set; }
}
