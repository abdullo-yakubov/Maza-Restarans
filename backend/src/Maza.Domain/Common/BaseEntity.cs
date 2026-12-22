namespace Maza.Domain.Common;

public abstract class GuidEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
}

public abstract class AuditableGuidEntity : GuidEntity, ISoftDeletable
{
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
