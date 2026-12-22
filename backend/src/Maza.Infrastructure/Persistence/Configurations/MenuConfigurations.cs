using Maza.Domain.Menu;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class MenuCategoryConfiguration : IEntityTypeConfiguration<MenuCategory>
{
    public void Configure(EntityTypeBuilder<MenuCategory> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NameRu).IsRequired();
        builder.Property(x => x.NameTj).IsRequired();
        builder.Property(x => x.NameEn).IsRequired();

        builder.HasOne(x => x.Venue).WithMany(v => v.MenuCategories)
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}

public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
{
    public void Configure(EntityTypeBuilder<MenuItem> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(255).IsRequired();
        builder.Property(x => x.IsAvailable).HasDefaultValue(true);
        builder.Property(x => x.IsHalal).HasDefaultValue(true);

        builder.HasOne(x => x.Venue).WithMany(v => v.MenuItems)
            .HasForeignKey(x => x.VenueId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.MenuCategory).WithMany(c => c.Items)
            .HasForeignKey(x => x.MenuCategoryId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Dish).WithMany()
            .HasForeignKey(x => x.DishId).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => x.Name).HasMethod("GIN").HasOperators("gin_trgm_ops");

        builder.HasQueryFilter(x => x.Venue!.DeletedAt == null);
    }
}
