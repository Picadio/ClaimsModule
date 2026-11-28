using ClaimsModule.Domain.Common;

namespace ClaimsModule.Domain.Claims;

public sealed class StoredClaimTransition : OrganizationRecord
{
    public ClaimStatus FromStatus { get; private set; }
    public ClaimStatus ToStatus { get; private set; }
    public string RequiredPermission { get; private set; } = null!;
}
