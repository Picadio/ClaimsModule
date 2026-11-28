using ClaimsModule.Application.Reserves.Ports;
using MediatR;

namespace ClaimsModule.Application.Reserves.Queries.FindPostingRecoveryWatermark;

public sealed record FindPostingRecoveryWatermarkQuery : IRequest<Guid?>;

internal sealed class FindPostingRecoveryWatermarkHandler(IReserveStore reserves)
    : IRequestHandler<FindPostingRecoveryWatermarkQuery, Guid?>
{
    public Task<Guid?> Handle(FindPostingRecoveryWatermarkQuery query, CancellationToken cancellationToken) =>
        reserves.FindLastPendingPostingIdAsync(cancellationToken);
}
