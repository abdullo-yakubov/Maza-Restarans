using Maza.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Phone).HasMaxLength(20).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(255);
        builder.Property(u => u.Nickname).HasMaxLength(50);
        builder.Property(u => u.Locale).HasMaxLength(5).HasDefaultValue("ru");
        builder.Property(u => u.Theme).HasMaxLength(10).HasDefaultValue("system");
        builder.Property(u => u.Status).HasMaxLength(20).HasDefaultValue("active");
        builder.Property(u => u.Level).HasDefaultValue((short)1);

        builder.HasIndex(u => u.Phone).IsUnique();
        builder.HasOne(u => u.DefaultCity).WithMany().HasForeignKey(u => u.DefaultCityId).OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(u => u.DeletedAt == null);
    }
}
