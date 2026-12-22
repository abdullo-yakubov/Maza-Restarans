using Maza.Domain.Identity;

namespace Maza.Domain.SystemEntities;

/// <summary>In-app notification queue — see ТЗ section 4.8.</summary>
public class Notification
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Type { get; set; } = string.Empty; // booking_reminder|review_reply|promotion|voting|...
    public string? Payload { get; set; } // JSON
    public bool IsRead { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

/// <summary>Registered push delivery target for a user — see ТЗ section 4.8.</summary>
public class PushToken
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public string Token { get; set; } = string.Empty;
    public string Platform { get; set; } = "web"; // web|android|ios|telegram
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
