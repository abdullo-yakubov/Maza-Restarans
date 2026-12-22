using Maza.Domain.Venues;

namespace Maza.Domain.Loyalty;

public class Promotion
{
    public long Id { get; set; }
    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }
    public string TitleRu { get; set; } = string.Empty;
    public string TitleTj { get; set; } = string.Empty;
    public string TitleEn { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? DiscountPercent { get; set; }
    public DateTimeOffset StartsAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EndsAt { get; set; }
    public bool IsPaid { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<PromoCode> Codes { get; set; } = new();
}

public class PromoCode
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public long PromotionId { get; set; }
    public Promotion? Promotion { get; set; }
    public int UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
