using Maza.Domain.Identity;

namespace Maza.Domain.Gamification;

public class Badge
{
    public long Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameRu { get; set; } = string.Empty;
    public string NameTj { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string? DescriptionRu { get; set; }
    public string? DescriptionTj { get; set; }
    public string? DescriptionEn { get; set; }
}

public class UserBadge
{
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public long BadgeId { get; set; }
    public Badge? Badge { get; set; }
    public DateTimeOffset AwardedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class GastroPassportEntry
{
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public long DishId { get; set; }
    public Catalog.Dish? Dish { get; set; }
    public DateTimeOffset UnlockedAt { get; set; } = DateTimeOffset.UtcNow;
}
