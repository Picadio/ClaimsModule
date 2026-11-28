using ClaimsModule.Application.Reference.Ports;
using MediatR;

namespace ClaimsModule.Application.Reference.Queries.SearchPolicies;

public sealed record SearchPoliciesQuery(string? Q) : IRequest<IReadOnlyList<PolicySearchResult>>;

public sealed record PolicySearchResult(Guid PolicyId, string PolicyNumber, string ClientName,
    DateOnly EffectiveDate, DateOnly ExpirationDate, string Status, IReadOnlyList<string> CoverageTypes);

internal sealed class SearchPoliciesHandler(IReferenceDataStore store)
    : IRequestHandler<SearchPoliciesQuery, IReadOnlyList<PolicySearchResult>>
{
    public Task<IReadOnlyList<PolicySearchResult>> Handle(SearchPoliciesQuery request,
        CancellationToken cancellationToken) => store.SearchPoliciesAsync(request.Q, cancellationToken);
}
