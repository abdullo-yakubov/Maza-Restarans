using Maza.Domain.SystemEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Action).HasMaxLength(50);
        builder.Property(x => x.EntityType).HasMaxLength(50);
        builder.Property(x => x.EntityId).HasMaxLength(64);
        builder.Property(x => x.Diff).HasColumnType("jsonb");
        builder.Property(x => x.Ip).HasMaxLength(45);

        builder.HasOne(x => x.Actor).WithMany()
            .HasForeignKey(x => x.ActorId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class ModerationQueueConfiguration : IEntityTypeConfiguration<ModerationQueue>
{
    public void Configure(EntityTypeBuilder<ModerationQueue> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EntityType).HasMaxLength(20);
        builder.Property(x => x.EntityId).HasMaxLength(64);
        builder.Property(x => x.Reason).HasMaxLength(255);
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("pending");

        builder.HasOne(x => x.Assignee).WithMany()
            .HasForeignKey(x => x.AssigneeId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class TranslationConfiguration : IEntityTypeConfiguration<Translation>
{
    public void Configure(EntityTypeBuilder<Translation> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EntityType).HasMaxLength(50);
        builder.Property(x => x.EntityId).HasMaxLength(64);
        builder.Property(x => x.Field).HasMaxLength(50);
        builder.Property(x => x.Locale).HasMaxLength(5);
        builder.HasIndex(x => new { x.EntityType, x.EntityId, x.Field, x.Locale }).IsUnique();
    }
}

public class FeatureFlagConfiguration : IEntityTypeConfiguration<FeatureFlag>
{
    public void Configure(EntityTypeBuilder<FeatureFlag> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(100);
        builder.HasIndex(x => x.Key).IsUnique();
    }
}

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(50);
        builder.Property(x => x.Payload).HasColumnType("jsonb");
        builder.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAt });
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class PushTokenConfiguration : IEntityTypeConfiguration<PushToken>
{
    public void Configure(EntityTypeBuilder<PushToken> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Token).HasMaxLength(512);
        builder.Property(x => x.Platform).HasMaxLength(20);
        builder.HasIndex(x => x.Token).IsUnique();
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class FilterPresetConfiguration : IEntityTypeConfiguration<FilterPreset>
{
    public void Configure(EntityTypeBuilder<FilterPreset> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.Property(x => x.FiltersJson).HasColumnType("jsonb");
        builder.HasIndex(x => x.UserId);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}
