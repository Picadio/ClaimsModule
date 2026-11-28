using ClaimsModule.Application.Reserves.Ports;
using ClaimsModule.Domain.Reserves;

namespace ClaimsModule.Application.Reserves.Services;

internal static class PendingReservePosting
{
    public static async Task<ReserveHistory?> FindAsync(IReserveStore reserves, ReservePostingTarget target,
        CancellationToken cancellationToken)
    {
        var claim = await reserves.FindClaimForUpdateAsync(target.ClaimId, cancellationToken);
        if (claim is null || claim.OrganizationEntityId != target.OrganizationId ||
            await reserves.FindHistoryAsync(target.ClaimId, target.TransactionId, cancellationToken) is not
                { IsPendingPosting: true } entry ||
            entry.PostingKey != target.PostingKey ||
            await reserves.FindComponentAsync(target.ClaimId, entry.ReserveId, null, cancellationToken) is null)
        {
            return null;
        }

        return entry;
    }
}
