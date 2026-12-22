using Maza.Domain.Catalog;

namespace Maza.Domain.Venues;

public class VenueFeature
{
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public long FeatureId { get; set; }
    public Feature? Feature { get; set; }
}
