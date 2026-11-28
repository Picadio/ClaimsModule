using ClaimsModule.Application.Reserves.Commands.DispatchReservePosting;
using ClaimsModule.Application.Reserves.Notifications;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ClaimsModule.Infrastructure.Jobs;

internal sealed class DispatchAfterApproval(BackgroundCommandRunner runner, ILogger<DispatchAfterApproval> logger)
    : INotificationHandler<ReservePostingReady>
{
    public async Task Handle(ReservePostingReady notification, CancellationToken cancellationToken)
    {
        var target = notification.Target;
        try
        {
            await runner.SendAsync(target.OrganizationId, new DispatchReservePostingCommand(target), cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Recovery can dispatch the committed posting.
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "GL dispatch for reserve transaction {TransactionId} will be retried by recovery.",
                target.TransactionId);
        }
    }
}
