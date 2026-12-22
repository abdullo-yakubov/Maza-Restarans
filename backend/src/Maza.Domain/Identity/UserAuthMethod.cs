namespace Maza.Domain.Identity;

public class UserAuthMethod
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string ProviderUid { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
