using Maza.Domain.Gamification;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
{
    public void Configure(EntityTypeBuilder<Badge> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
        builder.Property(x => x.Icon).HasMaxLength(50);
        builder.Property(x => x.DescriptionRu).HasMaxLength(280);
        builder.Property(x => x.DescriptionTj).HasMaxLength(280);
        builder.Property(x => x.DescriptionEn).HasMaxLength(280);
    }
}

public class UserBadgeConfiguration : IEntityTypeConfiguration<UserBadge>
{
    public void Configure(EntityTypeBuilder<UserBadge> builder)
    {
        builder.HasKey(x => new { x.UserId, x.BadgeId });
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Badge).WithMany()
            .HasForeignKey(x => x.BadgeId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null);
    }
}

public class GastroPassportEntryConfiguration : IEntityTypeConfiguration<GastroPassportEntry>
{
    public void Configure(EntityTypeBuilder<GastroPassportEntry> builder)
    {
        builder.HasKey(x => new { x.UserId, x.DishId });
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Dish).WithMany()
            .HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null);
    }
}
