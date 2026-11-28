using ClaimsModule.Application.Claims.Contracts;

namespace ClaimsModule.Application.Claims.Ports;

public interface IClaimMutationStore
{
    Task<StoredClaimMutation?> FindAsync(Guid claimId, Guid actorId, string keyHash, CancellationToken cancellationToken);
    void Add(StoredClaimMutation mutation);
}
