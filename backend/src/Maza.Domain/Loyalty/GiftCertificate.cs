using Maza.Domain.Identity;

namespace Maza.Domain.Loyalty;

public class GiftCertificate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BuyerId { get; set; }
    public User? Buyer { get; set; }
    public string RecipientPhone { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Status { get; set; } = "pending"; // pending | active | redeemed | expired
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
