using ClaimsModule.Domain.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClaimsModule.Persistence.Claims.Configurations;

internal sealed class ClaimDocumentConfiguration : IEntityTypeConfiguration<ClaimDocument>
{
    public void Configure(EntityTypeBuilder<ClaimDocument> document)
    {
        document.ToTable("ClaimDocuments");
        document.Property(row => row.FileName).HasMaxLength(120);
        document.Property(row => row.StorageKey).HasMaxLength(255).IsUnicode(false);
        document.Property(row => row.StorageProvider).HasMaxLength(30);
        document.Property(row => row.ContentType).HasMaxLength(120);
        document.Property(row => row.DocumentType).HasMaxLength(100);
        document.Property(row => row.Notes).HasMaxLength(2000);
        document.HasIndex(row => new { row.OrganizationEntityId, row.StorageKey }).IsUnique();
        document.HasIndex(row => new { row.OrganizationEntityId, row.ClaimId, row.CreatedAt });
        document.HasOne<Claim>().WithMany()
            .HasForeignKey(row => new { row.OrganizationEntityId, row.ClaimId })
            .HasPrincipalKey(row => new { row.OrganizationEntityId, row.Id }).OnDelete(DeleteBehavior.Restrict);
    }
}
