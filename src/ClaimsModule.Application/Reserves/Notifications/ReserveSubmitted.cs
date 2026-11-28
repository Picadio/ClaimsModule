using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Domain.Reserves;
using MediatR;

namespace ClaimsModule.Application.Reserves.Notifications;

internal sealed record ReserveSubmitted(Guid OrganizationId, Guid ClaimId, Guid CorrelationId, int Position,
    ReserveTransaction Transaction) : INotification;

internal sealed class RecordReserveAudit(IAuditLogService audit) : INotificationHandler<ReserveSubmitted>
{
    public Task Handle(ReserveSubmitted notification, CancellationToken cancellationToken)
    {
        var (organizationId, claimId, correlation, position, transaction) = notification;
        var data = new
        {
            transaction.ReserveId, Component = transaction.Component.ToString(), transaction.Amount,
            transaction.NewBalance, transaction.ChangeReason, transaction.ReplacesRejectedTransactionId,
            ApprovalStatus = transaction.ApprovalStatus.ToString()
        };
        audit.Append(new ClaimAuditEvent(organizationId, claimId, transaction.SubmittedByUserId, transaction.CreatedAt,
            correlation, "RESERVE_CREATED", "A reserve transaction was submitted.", new { transaction.PreviousBalance },
            data, transaction.Id, nameof(ReserveHistory), position++));

        if (transaction.ApprovalStatus == ReserveApprovalStatus.AutoApproved)
        {
            audit.Append(new ClaimAuditEvent(organizationId, claimId, transaction.SubmittedByUserId, transaction.CreatedAt,
                correlation, "RESERVE_AUTO_APPROVED", "The reserve transaction was automatically approved.",
                NewValues: data, RelatedEntityId: transaction.Id, RelatedEntityType: nameof(ReserveHistory), Position: position));
        }
        else if (transaction.RequiresManagerOverride)
        {
            audit.Append(new ClaimAuditEvent(organizationId, claimId, transaction.SubmittedByUserId, transaction.CreatedAt,
                correlation, "VALIDATION_ISSUE_ADDED", ReserveTransaction.LimitWarningMessage,
                NewValues: new { Code = ReserveTransaction.LimitWarningCode, Severity = "Warning" },
                RelatedEntityId: transaction.Id, RelatedEntityType: nameof(ReserveHistory), Position: position));
        }

        return Task.CompletedTask;
    }
}
