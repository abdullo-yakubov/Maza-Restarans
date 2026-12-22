using Maza.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class ExpertVerificationRequestConfiguration : IEntityTypeConfiguration<ExpertVerificationRequest>
{
    public void Configure(EntityTypeBuilder<ExpertVerificationRequest> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("pending");
        builder.Property(x => x.Comment).HasMaxLength(1000);
        builder.Property(x => x.DocumentsUrl).HasMaxLength(500);

        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.ReviewedBy).WithMany()
            .HasForeignKey(x => x.ReviewedById).OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null);
    }
}
