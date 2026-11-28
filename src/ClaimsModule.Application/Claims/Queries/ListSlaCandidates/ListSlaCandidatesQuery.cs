using ClaimsModule.Application.Claims.Ports;
using MediatR;

namespace ClaimsModule.Application.Claims.Queries.ListSlaCandidates;

public sealed record ListSlaCandidatesQuery(DateTimeOffset Now, Guid? AfterId, int PageSize)
    : IRequest<IReadOnlyList<Guid>>;

internal sealed class ListSlaCandidatesHandler(IClaimStore store)
    : IRequestHandler<ListSlaCandidatesQuery, IReadOnlyList<Guid>>
{
    public Task<IReadOnlyList<Guid>> Handle(ListSlaCandidatesQuery query, CancellationToken cancellationToken) =>
        store.ListSlaCandidatesAsync(query.Now, query.AfterId, query.PageSize, cancellationToken);
}
