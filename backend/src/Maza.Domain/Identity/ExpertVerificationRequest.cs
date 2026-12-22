namespace Maza.Domain.Identity;

public class ExpertVerificationRequest
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Status { get; set; } = "pending"; // pending | approved | rejected
    public string? Comment { get; set; }
    public string? DocumentsUrl { get; set; }
    public Guid? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
    public DateTimeOffset? ReviewedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
