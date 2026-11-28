using ClaimsModule.Application.Claims.Queries.ListClaimAudit;

namespace ClaimsModule.Application.Claims.Ports;

public interface IClaimAuditReader
{
    Task<ClaimAuditPage?> ReadPageAsync(Guid claimId, int page, int pageSize, CancellationToken cancellationToken);
}
