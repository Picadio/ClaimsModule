using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Domain.Idempotency;
using Microsoft.EntityFrameworkCore;

namespace ClaimsModule.Persistence.Claims.Stores;

internal sealed class SqlClaimMutationStore(ClaimsDbContext db) : IClaimMutationStore
{
    public Task<StoredClaimMutation?> FindAsync(Guid claimId, Guid actorId, string keyHash, CancellationToken cancellationToken) =>
        db.Set<ClaimMutationSubmission>().Where(row => row.ClaimId == claimId &&
                row.CreatedByUserId == actorId && row.KeyHash == keyHash)
            .Select(row => new StoredClaimMutation(claimId, actorId, row.CreatedAt, row.KeyHash, row.RequestHash, row.ResponseJson))
            .SingleOrDefaultAsync(cancellationToken);

    public void Add(StoredClaimMutation mutation) =>
        db.Add(new ClaimMutationSubmission(db.OrganizationId, mutation.ActorId, mutation.OccurredAt, mutation.ClaimId,
            mutation.KeyHash, mutation.RequestHash, mutation.ResponseJson));
}
