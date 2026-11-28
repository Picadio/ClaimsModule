using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Reserves.Ports;
using ClaimsModule.Application.Reserves.Services;
using ClaimsModule.Domain.Reserves;
using MediatR;

namespace ClaimsModule.Application.Reserves.Commands.FinishReservePosting;

public sealed record FinishReservePostingCommand(ReservePostingTarget Target, string JobId, string? FailureReason = null)
    : IRequest<bool>;

internal sealed class FinishReservePostingHandler(IReserveStore reserves, IClaimUnitOfWork unitOfWork,
    IAuditLogService audit, TimeProvider clock) : IRequestHandler<FinishReservePostingCommand, bool>
{
    public Task<bool> Handle(FinishReservePostingCommand command, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteClaimJobAsync(command.Target.ClaimId, async token =>
        {
            var entry = await PendingReservePosting.FindAsync(reserves, command.Target, token);
            var succeeded = command.FailureReason is null;
            if (entry is null || !entry.TryFinishPosting(command.JobId, command.Target.PostingKey, succeeded))
            {
                return false;
            }

            await unitOfWork.SaveAsync(token);
            AppendResult(entry, command.FailureReason, clock.GetUtcNow());
            await unitOfWork.SaveAsync(token);
            return true;
        }, cancellationToken);

    private void AppendResult(ReserveHistory entry, string? failureReason, DateTimeOffset now)
    {
        var succeeded = failureReason is null;
        var type = succeeded ? "GL_POSTING_SIMULATED" : "GL_POSTING_FAILED";
        var description = succeeded ? "A reserve GL posting was simulated." : "The reserve GL posting failed.";
        object values = succeeded
            ? SimulatedGlJournal.For(entry.Amount, entry.PostingKey, entry.PostingJobId!)
            : new { Reason = failureReason, entry.PostingKey, entry.PostingJobId };
        audit.Append(new ClaimAuditEvent(entry.OrganizationEntityId, entry.ClaimId, null, now,
            entry.PostingCorrelationId ?? Guid.NewGuid(), type, description,
            NewValues: values, RelatedEntityId: entry.Id, RelatedEntityType: nameof(ReserveHistory)));
    }
}
