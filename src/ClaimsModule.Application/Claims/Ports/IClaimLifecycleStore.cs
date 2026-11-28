using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Policies;
using ClaimsModule.Domain.Claims;

namespace ClaimsModule.Application.Claims.Ports;

public interface IClaimLifecycleStore
{
    Task<Claim?> FindForUpdateAsync(Guid claimId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ClaimTransitionRule>> ListTransitionsAsync(CancellationToken cancellationToken);
    Task<ClaimReserveFacts> ReadReserveFactsAsync(Guid claimId, CancellationToken cancellationToken);
    Task<StoredStatusChange?> FindStatusChangeAsync(Guid claimId, Guid userId, string keyHash,
        CancellationToken cancellationToken);
    void AddStatusChange(StoredStatusChange change);
}
