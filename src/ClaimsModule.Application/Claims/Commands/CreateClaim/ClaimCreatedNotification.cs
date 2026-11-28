using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Domain.Claims;
using MediatR;

namespace ClaimsModule.Application.Claims.Commands.CreateClaim;

internal sealed record ClaimCreatedNotification(Claim Claim, ClaimCreated Event, Guid CorrelationId) : INotification;

internal sealed class RecordClaimCreatedAudit(IAuditLogService audit) : INotificationHandler<ClaimCreatedNotification>
{
    public Task Handle(ClaimCreatedNotification notification, CancellationToken cancellationToken)
    {
        var (claim, created, correlationId) = notification;
        audit.Append(new ClaimAuditEvent(claim.OrganizationEntityId, claim.Id, claim.CreatedByUserId, created.OccurredAt,
            correlationId, "CLAIM_CREATED", "A claim was registered.", NewValues: new
            {
                claim.ClaimNumber,
                Status = claim.Status.ToString(),
                created.OccurredAt
            }));

        var position = 1;
        foreach (var warning in claim.Warnings)
        {
            audit.Append(new ClaimAuditEvent(claim.OrganizationEntityId, claim.Id, claim.CreatedByUserId, created.OccurredAt,
                correlationId, "VALIDATION_ISSUE_ADDED", warning.Message,
                NewValues: new { warning.Code, warning.Field, Severity = "Warning" }, RelatedEntityId: warning.Id,
                RelatedEntityType: nameof(ClaimWarning), Position: position++));
        }

        foreach (var party in claim.Parties)
        {
            audit.Append(ClaimAuditEvent.PartyAdded(claim, party, claim.CreatedByUserId, created.OccurredAt,
                correlationId, position++));
        }

        return Task.CompletedTask;
    }
}
