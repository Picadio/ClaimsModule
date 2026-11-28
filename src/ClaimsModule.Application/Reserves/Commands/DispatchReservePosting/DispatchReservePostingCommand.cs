using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Reserves.Ports;
using ClaimsModule.Application.Reserves.Services;
using MediatR;

namespace ClaimsModule.Application.Reserves.Commands.DispatchReservePosting;

public sealed record DispatchReservePostingCommand(ReservePostingTarget Target) : IRequest<bool>;

internal sealed class DispatchReservePostingHandler(IReserveStore reserves, IClaimUnitOfWork unitOfWork,
    IReservePostingQueue? queue = null) : IRequestHandler<DispatchReservePostingCommand, bool>
{
    public Task<bool> Handle(DispatchReservePostingCommand command, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteClaimJobAsync(command.Target.ClaimId, async token =>
        {
            var entry = await PendingReservePosting.FindAsync(reserves, command.Target, token);
            if (entry is null || entry.PostingJobId is not null || queue is null)
            {
                return false;
            }

            var jobId = queue.Enqueue(command.Target);
            entry.AssignPostingJob(jobId, Guid.NewGuid());
            await unitOfWork.SaveAsync(token);
            return true;
        }, cancellationToken);
}
