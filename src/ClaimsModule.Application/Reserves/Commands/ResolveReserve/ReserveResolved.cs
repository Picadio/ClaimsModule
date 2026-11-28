using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Domain.Reserves;
using MediatR;

namespace ClaimsModule.Application.Reserves.Commands.ResolveReserve;

internal sealed record ReserveResolved(Guid OrganizationId, Guid ClaimId, Guid ActorId, DateTimeOffset OccurredAt,
    Guid CorrelationId, ReserveDecision Decision, decimal PreviousBalance, decimal CurrentBalance,
    ReserveTransaction Transaction) : INotification;

internal sealed class RecordReserveDecisionAudit(IAuditLogService audit) : INotificationHandler<ReserveResolved>
{
    public Task Handle(ReserveResolved notification, CancellationToken cancellationToken)
    {
        var (organizationId, claimId, actorId, now, correlation, decision, previous, current, transaction) = notification;
        var (type, description) = decision switch
        {
            ReserveDecision.Approve => ("RESERVE_APPROVED", "A reserve transaction was approved."),
            ReserveDecision.Reject => ("RESERVE_REJECTED", "A reserve transaction was rejected."),
            ReserveDecision.Retract => ("RESERVE_RETRACTED", "A reserve transaction was retracted."),
            _ => throw new ArgumentOutOfRangeException(nameof(notification))
        };

        audit.Append(new ClaimAuditEvent(organizationId, claimId, actorId, now, correlation, type, description,
            new { ApprovalStatus = nameof(ReserveApprovalStatus.PendingApproval), Balance = previous, transaction.RejectionReason },
            new { ApprovalStatus = transaction.ApprovalStatus.ToString(), Balance = current, transaction.Amount,
                PostingStatus = transaction.PostingStatus.ToString() }, transaction.Id, nameof(ReserveHistory)));
        return Task.CompletedTask;
    }
}
