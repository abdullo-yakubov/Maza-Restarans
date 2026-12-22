using Maza.Domain.UserActions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.HasKey(x => new { x.UserId, x.VenueId });
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Venue).WithMany()
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null && x.Venue!.DeletedAt == null);
    }
}

public class VisitConfiguration : IEntityTypeConfiguration<Visit>
{
    public void Configure(EntityTypeBuilder<Visit> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Venue).WithMany()
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null && x.Venue!.DeletedAt == null);
    }
}

public class FollowConfiguration : IEntityTypeConfiguration<Follow>
{
    public void Configure(EntityTypeBuilder<Follow> builder)
    {
        builder.HasKey(x => new { x.FollowerId, x.FollowingId });
        builder.HasOne(x => x.Follower).WithMany()
            .HasForeignKey(x => x.FollowerId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Following).WithMany()
            .HasForeignKey(x => x.FollowingId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Follower!.DeletedAt == null && x.Following!.DeletedAt == null);
    }
}
