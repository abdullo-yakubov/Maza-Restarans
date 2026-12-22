using Maza.Domain.Venues;

namespace Maza.Domain.Cabinet;

public class Subscription
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public string Plan { get; set; } = "basic";
    public string Status { get; set; } = "active";
    public DateTimeOffset StartedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExpiresAt { get; set; }
}

public class PromotionCampaign
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public string Type { get; set; } = "top_listing"; // top_listing | banner
    public string Status { get; set; } = "pending";
    public decimal Budget { get; set; }
    public DateTimeOffset StartsAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EndsAt { get; set; }
    public long Impressions { get; set; }
    public long Clicks { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
