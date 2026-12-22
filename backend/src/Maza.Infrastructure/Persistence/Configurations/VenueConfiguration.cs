using Maza.Domain.Venues;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class VenueConfiguration : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("draft");
        builder.Property(x => x.IsHalal).HasDefaultValue(true);
        builder.Property(x => x.HasAlcohol).HasDefaultValue(false);
        builder.Property(x => x.IsVerified).HasDefaultValue(false);
        builder.Property(x => x.RatingOverall).HasColumnType("numeric(3,2)").HasDefaultValue(0m);
        builder.Property(x => x.ReviewsCount).HasDefaultValue(0);
        builder.Property(x => x.PricesMatchMenuScore).HasColumnType("numeric(3,2)");
        builder.Property(x => x.PortionsMatchPhotoScore).HasColumnType("numeric(3,2)");
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.Location).HasColumnType("geography (point, 4326)");

        builder.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.District).WithMany().HasForeignKey(x => x.DistrictId).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.Location).HasMethod("GIST");
        builder.HasIndex(x => x.Name).HasMethod("GIN").HasOperators("gin_trgm_ops");
        builder.HasIndex(x => new { x.Status, x.RatingOverall });

        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}

public class VenueCuisineConfiguration : IEntityTypeConfiguration<VenueCuisine>
{
    public void Configure(EntityTypeBuilder<VenueCuisine> builder)
    {
        builder.HasKey(x => new { x.VenueId, x.CuisineId });
        builder.HasOne(x => x.Venue).WithMany(v => v.VenueCuisines)
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Cuisine).WithMany()
            .HasForeignKey(x => x.CuisineId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class VenueFeatureConfiguration : IEntityTypeConfiguration<VenueFeature>
{
    public void Configure(EntityTypeBuilder<VenueFeature> builder)
    {
        builder.HasKey(x => new { x.VenueId, x.FeatureId });
        builder.HasOne(x => x.Venue).WithMany(v => v.VenueFeatures)
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Feature).WithMany()
            .HasForeignKey(x => x.FeatureId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class VenueHoursConfiguration : IEntityTypeConfiguration<VenueHours>
{
    public void Configure(EntityTypeBuilder<VenueHours> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Venue).WithMany(v => v.Hours)
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class VenueMediaConfiguration : IEntityTypeConfiguration<VenueMedia>
{
    public void Configure(EntityTypeBuilder<VenueMedia> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(10);
        builder.HasOne(x => x.Venue).WithMany(v => v.Media)
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}
