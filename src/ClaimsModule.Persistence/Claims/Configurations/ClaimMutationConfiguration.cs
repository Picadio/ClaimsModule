using ClaimsModule.Domain.Claims;
using ClaimsModule.Domain.Idempotency;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsModule.Persistence.Claims.Configurations;

internal sealed class ClaimMutationConfiguration : IEntityTypeConfiguration<ClaimMutationSubmission>
{
    public void Configure(EntityTypeBuilder<ClaimMutationSubmission> submission)
    {
        submission.ToTable("ClaimMutationSubmissions");
        submission.Property(row => row.CreatedByUserId).IsRequired();
        submission.Property(row => row.KeyHash).HasMaxLength(64).IsUnicode(false);
        submission.Property(row => row.RequestHash).HasMaxLength(64).IsUnicode(false);
        submission.HasIndex(row => new { row.OrganizationEntityId, row.ClaimId, row.CreatedByUserId, row.KeyHash }).IsUnique();
        submission.HasOne<Claim>().WithMany()
            .HasForeignKey(row => new { row.OrganizationEntityId, row.ClaimId })
            .HasPrincipalKey(row => new { row.OrganizationEntityId, row.Id }).OnDelete(DeleteBehavior.Restrict);
    }
}
