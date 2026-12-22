using Maza.Domain.Venues;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class VenuePriceHistoryConfiguration : IEntityTypeConfiguration<VenuePriceHistory>
{
    public void Configure(EntityTypeBuilder<VenuePriceHistory> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.VenueId, x.Date }).IsUnique();
        builder.HasOne(x => x.Venue).WithMany().HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}
