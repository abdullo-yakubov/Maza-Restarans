using Maza.Domain.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class AnalyticsEventConfiguration : IEntityTypeConfiguration<AnalyticsEvent>
{
    public void Configure(EntityTypeBuilder<AnalyticsEvent> builder)
    {
        builder.ToTable("analytics_events");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EventType).HasMaxLength(20).IsRequired();
        builder.Property(x => x.SessionId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Metadata).HasColumnType("jsonb");

        // Funnel/overview queries always filter by type + a date range, or by session to
        // correlate steps within a visit — these are the two access patterns to optimize for.
        builder.HasIndex(x => new { x.EventType, x.CreatedAt });
        builder.HasIndex(x => new { x.SessionId, x.CreatedAt });
        builder.HasIndex(x => new { x.VenueId, x.EventType, x.CreatedAt });
        builder.HasIndex(x => x.UserId);

        builder.HasOne<Domain.Identity.User>().WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<Domain.Venues.Venue>().WithMany()
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.SetNull);
    }
}
