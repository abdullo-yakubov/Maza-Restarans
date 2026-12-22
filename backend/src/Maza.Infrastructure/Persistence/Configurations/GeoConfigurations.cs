using Maza.Domain.Geo;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NameRu).IsRequired();
        builder.Property(x => x.NameTj).IsRequired();
        builder.Property(x => x.NameEn).IsRequired();
        builder.Property(x => x.RegionCode).HasMaxLength(20);
    }
}

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NameRu).IsRequired();
        builder.Property(x => x.NameTj).IsRequired();
        builder.Property(x => x.NameEn).IsRequired();

        builder.HasOne(x => x.City).WithMany(c => c.Districts)
            .HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Cascade);
    }
}
