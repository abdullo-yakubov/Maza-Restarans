namespace Maza.Domain.Venues;

public class VenueHours
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public short Weekday { get; set; }
    public TimeOnly OpenTime { get; set; }
    public TimeOnly CloseTime { get; set; }
    public bool IsRamadan { get; set; }
}
