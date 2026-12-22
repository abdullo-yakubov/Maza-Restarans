using Maza.Domain.Identity;

namespace Maza.Domain.Media;

public class MediaAsset
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerUserId { get; set; }
    public User? OwnerUser { get; set; }
    public string Type { get; set; } = "photo"; // photo | video | voice
    public string Url { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public bool Consumed { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
