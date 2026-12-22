namespace Maza.Domain.Venues;

public class VenuePriceHistory
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public DateOnly Date { get; set; }
    public int AvgCheck { get; set; }
}
