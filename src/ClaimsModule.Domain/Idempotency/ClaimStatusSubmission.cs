using ClaimsModule.Domain.Common;

namespace ClaimsModule.Domain.Idempotency;

public sealed class ClaimStatusSubmission : OrganizationRecord
{
    public Guid ClaimId { get; private set; }
    public string KeyHash { get; private set; } = null!;
    public string RequestHash { get; private set; } = null!;
    public string ResponseJson { get; private set; } = null!;

    private ClaimStatusSubmission()
    {
    }

    public ClaimStatusSubmission(Guid organizationId, Guid userId, DateTimeOffset createdAt, Guid claimId,
        string keyHash, string requestHash, string responseJson) : base(organizationId, userId, createdAt)
    {
        ClaimId = claimId;
        KeyHash = keyHash;
        RequestHash = requestHash;
        ResponseJson = responseJson;
    }
}
