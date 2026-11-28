using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using MediatR;

namespace ClaimsModule.Application.Reserves.Commands.EnableReserveOverride;

internal sealed record ReserveOverrideEnabled(Guid OrganizationId, Guid ClaimId, Guid ActorId, DateTimeOffset OccurredAt,
    Guid CorrelationId, string Reason) : INotification;

internal sealed class RecordReserveOverrideAudit(IAuditLogService audit) : INotificationHandler<ReserveOverrideEnabled>
{
    public Task Handle(ReserveOverrideEnabled notification, CancellationToken cancellationToken)
    {
        var (organizationId, claimId, actorId, occurredAt, correlationId, reason) = notification;
        audit.Append(new ClaimAuditEvent(organizationId, claimId, actorId, occurredAt, correlationId,
            "RESERVE_LIMIT_OVERRIDE_ENABLED", "A manager enabled the reserve limit override.",
            new { ReserveLimitOverrideEnabled = false }, new { ReserveLimitOverrideEnabled = true, Reason = reason }));
        return Task.CompletedTask;
    }
}
