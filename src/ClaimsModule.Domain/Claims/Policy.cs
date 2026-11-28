using ClaimsModule.Domain.Common;

namespace ClaimsModule.Domain.Claims;

public sealed class Policy : OrganizationRecord
{
    public string PolicyNumber { get; private set; } = null!;
    public string ClientName { get; private set; } = null!;
    public DateOnly EffectiveDate { get; private set; }
    public DateOnly ExpirationDate { get; private set; }
    public string Status { get; private set; } = null!;
    public string CoverageTypes { get; private set; } = null!;
}
