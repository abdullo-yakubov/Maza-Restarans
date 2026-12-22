using Maza.Domain.Identity;

namespace Maza.Domain.SystemEntities;

public class ModerationQueue
{
    public long Id { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public string Status { get; set; } = "pending";
    public Guid? AssigneeId { get; set; }
    public User? Assignee { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
