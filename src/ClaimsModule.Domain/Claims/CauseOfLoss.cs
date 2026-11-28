using ClaimsModule.Domain.Common;

namespace ClaimsModule.Domain.Claims;

public sealed class CauseOfLoss : OrganizationRecord
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string PerilCategory { get; private set; } = null!;
    public bool IsActive { get; private set; }
}
