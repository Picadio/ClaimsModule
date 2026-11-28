using ClaimsModule.Application.Documents.Ports;
using ClaimsModule.Domain.Claims;
using Microsoft.EntityFrameworkCore;

namespace ClaimsModule.Persistence.Claims.Stores;

internal sealed class SqlClaimDocumentStore(ClaimsDbContext db) : IClaimDocumentStore
{
    public async Task<IReadOnlyList<ClaimDocument>?> ListAsync(Guid claimId, CancellationToken cancellationToken)
    {
        if (!await db.Set<Claim>().AnyAsync(claim => claim.Id == claimId, cancellationToken))
        {
            return null;
        }

        return await VisibleDocuments(claimId).OrderByDescending(document => document.CreatedAt)
            .ThenByDescending(document => document.Id).ToListAsync(cancellationToken);
    }

    public Task<ClaimDocument?> FindAsync(Guid claimId, Guid documentId, CancellationToken cancellationToken) =>
        VisibleDocuments(claimId).SingleOrDefaultAsync(document => document.Id == documentId, cancellationToken);

    public void Add(ClaimDocument document) => db.Add(document);

    private IQueryable<ClaimDocument> VisibleDocuments(Guid claimId) => db.Set<ClaimDocument>().AsNoTracking()
        .Where(document => document.ClaimId == claimId && db.Set<Claim>().Any(claim => claim.Id == document.ClaimId));
}
