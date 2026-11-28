using ClaimsModule.Domain.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsModule.Persistence.Claims.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> user)
    {
        user.ToTable("Users");
        user.Property(row => row.UserName).HasMaxLength(64).IsRequired();
        user.Property(row => row.NormalizedUserName).HasMaxLength(64).IsRequired();
        user.Property(row => row.DisplayName).HasMaxLength(255).IsRequired();
        user.Property(row => row.Role)
            .HasConversion(role => role.ToName(), name => UserRoleNames.FromName(name))
            .HasMaxLength(32).IsRequired();
        user.Property(row => row.PasswordHash).HasMaxLength(512).IsRequired();
        user.Property(row => row.RegistrationKeyHash).HasMaxLength(64).IsUnicode(false);
        user.HasIndex(row => new { row.OrganizationEntityId, row.NormalizedUserName }).IsUnique();
        user.HasIndex(row => new { row.OrganizationEntityId, row.RegistrationKeyHash }).IsUnique();
    }
}
