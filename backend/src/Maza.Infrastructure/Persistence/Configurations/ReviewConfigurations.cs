using Maza.Domain.Reviews;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Purpose).HasMaxLength(20);
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("published");
        builder.Property(x => x.AntifraudScore).HasColumnType("numeric(3,2)");
        builder.Property(x => x.VisitLocation).HasColumnType("geography (point, 4326)");
        builder.Property(x => x.VisitVerified).HasDefaultValue(false);

        builder.HasOne(x => x.Venue).WithMany(v => v.Reviews)
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.VenueId, x.Status });

        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

public class ReviewMediaConfiguration : IEntityTypeConfiguration<ReviewMedia>
{
    public void Configure(EntityTypeBuilder<ReviewMedia> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(10);
        builder.HasOne(x => x.Review).WithMany(r => r.Media)
            .HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Review!.DeletedAt == null);
    }
}

public class ReviewTagConfiguration : IEntityTypeConfiguration<ReviewTag>
{
    public void Configure(EntityTypeBuilder<ReviewTag> builder)
    {
        builder.HasKey(x => new { x.ReviewId, x.Tag });
        builder.Property(x => x.Tag).HasMaxLength(40);
        builder.HasOne(x => x.Review).WithMany(r => r.Tags)
            .HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Review!.DeletedAt == null);
    }
}

public class ReviewLikeConfiguration : IEntityTypeConfiguration<ReviewLike>
{
    public void Configure(EntityTypeBuilder<ReviewLike> builder)
    {
        builder.HasKey(x => new { x.ReviewId, x.UserId });
        builder.HasOne(x => x.Review).WithMany(r => r.Likes)
            .HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Review!.DeletedAt == null && x.User!.DeletedAt == null);
    }
}

public class ReviewReplyConfiguration : IEntityTypeConfiguration<ReviewReply>
{
    public void Configure(EntityTypeBuilder<ReviewReply> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Review).WithMany(r => r.Replies)
            .HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Venue).WithMany()
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Author).WithMany()
            .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => x.Review!.DeletedAt == null && x.Venue!.DeletedAt == null && x.Author!.DeletedAt == null);
    }
}

public class ReviewReportConfiguration : IEntityTypeConfiguration<ReviewReport>
{
    public void Configure(EntityTypeBuilder<ReviewReport> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Reason).HasMaxLength(255);
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("pending");

        builder.HasOne(x => x.Review).WithMany(r => r.Reports)
            .HasForeignKey(x => x.ReviewId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Reporter).WithMany()
            .HasForeignKey(x => x.ReporterId).OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(x => x.Review!.DeletedAt == null && x.Reporter!.DeletedAt == null);
    }
}
