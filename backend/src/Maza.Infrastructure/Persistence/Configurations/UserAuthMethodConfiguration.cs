using Maza.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Maza.Infrastructure.Persistence.Configurations;

public class UserAuthMethodConfiguration : IEntityTypeConfiguration<UserAuthMethod>
{
    public void Configure(EntityTypeBuilder<UserAuthMethod> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Provider).HasMaxLength(20).IsRequired();
        builder.Property(x => x.ProviderUid).HasMaxLength(255).IsRequired();

        builder.HasIndex(x => new { x.Provider, x.ProviderUid }).IsUnique();

        builder.HasOne(x => x.User).WithMany(u => u.AuthMethods)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(x => x.User!.DeletedAt == null);
    }
}
