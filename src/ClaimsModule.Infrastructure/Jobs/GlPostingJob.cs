using ClaimsModule.Application.Reserves;
using ClaimsModule.Application.Reserves.Commands.FinishReservePosting;
using Hangfire.Server;

namespace ClaimsModule.Infrastructure.Jobs;

internal sealed class GlPostingJob(BackgroundCommandRunner runner)
{
    public async Task PostAsync(ReservePostingTarget target, PerformContext context, CancellationToken cancellationToken)
    {
        await runner.SendAsync(target.OrganizationId, new FinishReservePostingCommand(target, context.BackgroundJob.Id),
            cancellationToken);
    }
}
