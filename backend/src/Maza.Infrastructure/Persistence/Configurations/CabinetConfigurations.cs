using Maza.Domain.Cabinet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
{
    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Position).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("open");
        builder.HasOne(x => x.Venue).WithMany().HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
{
    public void Configure(EntityTypeBuilder<Subscription> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Plan).HasMaxLength(20).HasDefaultValue("basic");
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("active");
        builder.HasIndex(x => x.VenueId).IsUnique();
        builder.HasOne(x => x.Venue).WithMany().HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class PromotionCampaignConfiguration : IEntityTypeConfiguration<PromotionCampaign>
{
    public void Configure(EntityTypeBuilder<PromotionCampaign> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(20);
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("pending");
        builder.Property(x => x.Budget).HasColumnType("numeric(12,2)");
        builder.HasOne(x => x.Venue).WithMany().HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class VenueStaffConfiguration : IEntityTypeConfiguration<VenueStaff>
{
    public void Configure(EntityTypeBuilder<VenueStaff> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Role).HasMaxLength(20).HasDefaultValue("manager");
        builder.HasIndex(x => new { x.VenueId, x.UserId }).IsUnique();
        builder.HasOne(x => x.Venue).WithMany(v => v.VenueStaffEntries).HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class VenueStatsDailyConfiguration : IEntityTypeConfiguration<VenueStatsDaily>
{
    public void Configure(EntityTypeBuilder<VenueStatsDaily> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.VenueId, x.Date }).IsUnique();
        builder.HasOne(x => x.Venue).WithMany().HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}
