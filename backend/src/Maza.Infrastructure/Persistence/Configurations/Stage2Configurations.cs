using Maza.Domain.Loyalty;
using Maza.Domain.Social;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TitleRu).HasMaxLength(255);
        builder.Property(x => x.TitleTj).HasMaxLength(255);
        builder.Property(x => x.TitleEn).HasMaxLength(255);
        builder.HasOne(x => x.Venue).WithMany().HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class PromoCodeConfiguration : IEntityTypeConfiguration<PromoCode>
{
    public void Configure(EntityTypeBuilder<PromoCode> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasOne(x => x.Promotion).WithMany(p => p.Codes)
            .HasForeignKey(x => x.PromotionId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Promotion!.Venue!.DeletedAt == null);
    }
}

public class LoyaltyAccountConfiguration : IEntityTypeConfiguration<LoyaltyAccount>
{
    public void Configure(EntityTypeBuilder<LoyaltyAccount> builder)
    {
        builder.HasKey(x => x.UserId);
        builder.HasOne(x => x.User).WithOne()
            .HasForeignKey<LoyaltyAccount>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null);
    }
}

public class PointTransactionConfiguration : IEntityTypeConfiguration<PointTransaction>
{
    public void Configure(EntityTypeBuilder<PointTransaction> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(20);
        builder.Property(x => x.RefId).HasMaxLength(64);
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null);
    }
}

public class GiftCertificateConfiguration : IEntityTypeConfiguration<GiftCertificate>
{
    public void Configure(EntityTypeBuilder<GiftCertificate> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RecipientPhone).HasMaxLength(20);
        builder.Property(x => x.Code).HasMaxLength(20);
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("pending");
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasOne(x => x.Buyer).WithMany()
            .HasForeignKey(x => x.BuyerId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Buyer!.DeletedAt == null);
    }
}

public class VotingRoomConfiguration : IEntityTypeConfiguration<VotingRoom>
{
    public void Configure(EntityTypeBuilder<VotingRoom> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ShareCode).HasMaxLength(10);
        builder.Property(x => x.Status).HasMaxLength(10).HasDefaultValue("open");
        builder.HasIndex(x => x.ShareCode).IsUnique();
        builder.HasOne(x => x.Owner).WithMany()
            .HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Owner!.DeletedAt == null);
    }
}

public class VotingCandidateConfiguration : IEntityTypeConfiguration<VotingCandidate>
{
    public void Configure(EntityTypeBuilder<VotingCandidate> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Room).WithMany(r => r.Candidates)
            .HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Venue).WithMany()
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class VoteConfiguration : IEntityTypeConfiguration<Vote>
{
    public void Configure(EntityTypeBuilder<Vote> builder)
    {
        builder.HasKey(x => new { x.RoomId, x.UserId, x.VenueId });
        builder.HasOne(x => x.Room).WithMany()
            .HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Venue).WithMany()
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null && x.Venue!.DeletedAt == null);
    }
}
