using Maza.Domain.Venues;

namespace Maza.Domain.Cabinet;

public class VenueStatsDaily
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public DateOnly Date { get; set; }
    public int Views { get; set; }
    public int Calls { get; set; }
    public int Routes { get; set; }
    public int Clicks { get; set; }
    public int Bookings { get; set; }
}
