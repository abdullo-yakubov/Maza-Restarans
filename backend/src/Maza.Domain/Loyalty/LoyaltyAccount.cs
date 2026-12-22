using Maza.Domain.Identity;

namespace Maza.Domain.Loyalty;

public class LoyaltyAccount
{
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public int PointsBalance { get; set; }
}

public class PointTransaction
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public int Amount { get; set; }
    public string Type { get; set; } = "earn"; // earn | spend | cashback
    public string? RefId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
