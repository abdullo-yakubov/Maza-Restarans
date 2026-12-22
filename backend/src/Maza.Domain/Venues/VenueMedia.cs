namespace Maza.Domain.Venues;

public class VenueMedia
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public string Type { get; set; } = "photo";
    public string Url { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsCover { get; set; }
}
