using ClaimsModule.Application.Reserves;
using ClaimsModule.Application.Reserves.Ports;
using Hangfire;

namespace ClaimsModule.Infrastructure.Jobs;

internal sealed class HangfireReservePostingQueue(IBackgroundJobClient jobs) : IReservePostingQueue
{
    public string Enqueue(ReservePostingTarget target) => jobs.Enqueue<GlPostingJob>(
        job => job.PostAsync(target, null!, CancellationToken.None));
}
