using ClaimsModule.Domain.Common;

namespace ClaimsModule.Domain.Claims;

public sealed class ClaimAuditEntry : OrganizationRecord
{
    public Guid ClaimId { get; private set; }
    public Guid CorrelationId { get; private set; }
    public string EventType { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public Guid? RelatedEntityId { get; private set; }
    public string? RelatedEntityType { get; private set; }
    public int Position { get; private set; }

    private ClaimAuditEntry()
    {
    }

    public ClaimAuditEntry(Guid organizationId, Guid? actorId, DateTimeOffset createdAt, Guid claimId, Guid correlationId,
        string eventType, string description, string? oldValues, string? newValues, Guid? relatedEntityId,
        string? relatedEntityType, int position)
        : base(organizationId, actorId, createdAt)
    {
        ClaimId = claimId;
        CorrelationId = correlationId;
        EventType = eventType;
        Description = description;
        OldValues = oldValues;
        NewValues = newValues;
        RelatedEntityId = relatedEntityId;
        RelatedEntityType = relatedEntityType;
        Position = position;
    }
}
