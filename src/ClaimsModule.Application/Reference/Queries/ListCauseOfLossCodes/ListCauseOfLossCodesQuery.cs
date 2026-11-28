using ClaimsModule.Application.Reference.Ports;
using MediatR;

namespace ClaimsModule.Application.Reference.Queries.ListCauseOfLossCodes;

public sealed record ListCauseOfLossCodesQuery(string? PerilCategory) : IRequest<IReadOnlyList<CauseOfLossCode>>;

public sealed record CauseOfLossCode(string Code, string Name, string PerilCategory);

internal sealed class ListCauseOfLossCodesHandler(IReferenceDataStore store)
    : IRequestHandler<ListCauseOfLossCodesQuery, IReadOnlyList<CauseOfLossCode>>
{
    public Task<IReadOnlyList<CauseOfLossCode>> Handle(ListCauseOfLossCodesQuery request,
        CancellationToken cancellationToken) => store.ListCauseOfLossCodesAsync(request.PerilCategory, cancellationToken);
}
