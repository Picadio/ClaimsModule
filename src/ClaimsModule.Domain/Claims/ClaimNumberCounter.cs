using ClaimsModule.Domain.Common;

namespace ClaimsModule.Domain.Claims;

public sealed class ClaimNumberCounter : OrganizationRecord
{
    public int Year { get; private set; }
    public int LastIssued { get; private set; }

    private ClaimNumberCounter()
    {
    }

    public ClaimNumberCounter(Guid organizationId, int year, DateTimeOffset createdAt)
        : base(organizationId, null, createdAt)
    {
        Year = year;
    }

    public int Advance() => ++LastIssued;
}
