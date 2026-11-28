using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Domain.Reserves;
using MediatR;

namespace ClaimsModule.Application.Reserves.Notifications;

public sealed record ReservePostingReady(ReservePostingTarget Target) : INotification
{
    internal static Task RequestAsync(IPublisher publisher, Guid organizationId, Guid claimId,
        ReserveTransaction? transaction, CancellationToken cancellationToken) =>
        transaction is
        {
            ApprovalStatus: ReserveApprovalStatus.AutoApproved or ReserveApprovalStatus.Approved,
            PostingStatus: ReservePostingStatus.Pending
        }
            ? publisher.Publish(new ReservePostingReady(new ReservePostingTarget(organizationId, claimId,
                transaction.Id, transaction.PostingKey)), cancellationToken)
            : Task.CompletedTask;
}
