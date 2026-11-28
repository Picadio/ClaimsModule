using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Security.Contracts;
using ClaimsModule.Domain.Claims;

namespace ClaimsModule.Application.Claims.Services;

internal sealed class ClaimIntake(IClaimStore store)
{
    public async Task<Claim> PrepareAsync(CreateClaimRequest request, UserIdentity user, DateTimeOffset reportedAt,
        int sequence, CancellationToken cancellationToken)
    {
        var policy = request.PolicyId is Guid id ? await store.FindPolicyAsync(id, cancellationToken) : null;
        var cause = request.LossEvent.CauseOfLossCode.Trim().ToUpperInvariant();
        var activeCause = await store.IsCauseActiveAsync(cause, cancellationToken);
        return Claim.Report(user.OrganizationEntityId, user.UserId, reportedAt, sequence,
            new FnolDetails(request.ClaimType, request.LossEvent, request.Parties, request.RiskObjects ?? [],
                request.Severity ?? ClaimSeverity.Standard), policy, activeCause);
    }
}
