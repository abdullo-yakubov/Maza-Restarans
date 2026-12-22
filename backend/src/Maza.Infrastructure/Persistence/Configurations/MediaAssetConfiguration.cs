using Maza.Domain.Media;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class MediaAssetConfiguration : IEntityTypeConfiguration<MediaAsset>
{
    public void Configure(EntityTypeBuilder<MediaAsset> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(10);
        builder.Property(x => x.Url).IsRequired();

        builder.HasOne(x => x.OwnerUser).WithMany()
            .HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.OwnerUserId, x.Consumed });

        builder.HasQueryFilter(x => x.OwnerUser!.DeletedAt == null);
    }
}
