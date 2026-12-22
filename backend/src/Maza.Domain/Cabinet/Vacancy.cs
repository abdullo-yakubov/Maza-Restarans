using Maza.Domain.Venues;

namespace Maza.Domain.Cabinet;

public class Vacancy
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public string Position { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Salary { get; set; }
    public string? Contact { get; set; }
    public string Status { get; set; } = "open";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
