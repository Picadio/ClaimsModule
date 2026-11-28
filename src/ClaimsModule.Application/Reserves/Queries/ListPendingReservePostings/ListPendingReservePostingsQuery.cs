using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Application.Reserves.Ports;
using MediatR;

namespace ClaimsModule.Application.Reserves.Queries.ListPendingReservePostings;

public sealed record ListPendingReservePostingsQuery(Guid? AfterId, int PageSize, Guid? ThroughId = null)
    : IRequest<IReadOnlyList<ReservePostingCandidate>>;

internal sealed class ListPendingReservePostingsHandler(IReserveStore reserves)
    : IRequestHandler<ListPendingReservePostingsQuery, IReadOnlyList<ReservePostingCandidate>>
{
    public Task<IReadOnlyList<ReservePostingCandidate>> Handle(ListPendingReservePostingsQuery query,
        CancellationToken cancellationToken) =>
        reserves.ListPendingPostingsAsync(query.AfterId, query.PageSize, query.ThroughId, cancellationToken);
}
