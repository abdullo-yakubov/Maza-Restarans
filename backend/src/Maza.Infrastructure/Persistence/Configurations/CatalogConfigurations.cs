using Maza.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class VenueCategoryConfiguration : IEntityTypeConfiguration<VenueCategory>
{
    public void Configure(EntityTypeBuilder<VenueCategory> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public class CuisineConfiguration : IEntityTypeConfiguration<Cuisine>
{
    public void Configure(EntityTypeBuilder<Cuisine> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public class FeatureConfiguration : IEntityTypeConfiguration<Feature>
{
    public void Configure(EntityTypeBuilder<Feature> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired();
        builder.Property(x => x.Icon).HasMaxLength(50);
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public class DishConfiguration : IEntityTypeConfiguration<Dish>
{
    public void Configure(EntityTypeBuilder<Dish> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.NameRu).HasMethod("GIN").HasOperators("gin_trgm_ops");
    }
}

public class DishRatingConfiguration : IEntityTypeConfiguration<DishRating>
{
    public void Configure(EntityTypeBuilder<DishRating> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Rating).IsRequired();
        builder.HasOne(x => x.Venue).WithMany()
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Dish).WithMany()
            .HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.UserId, x.VenueId, x.DishId }).IsUnique();
        builder.HasQueryFilter(x => x.User!.DeletedAt == null && x.Venue!.DeletedAt == null);
    }
}
