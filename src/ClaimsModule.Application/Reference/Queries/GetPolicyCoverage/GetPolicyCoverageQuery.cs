using ClaimsModule.Application.Reference.Ports;
using MediatR;

namespace ClaimsModule.Application.Reference.Queries.GetPolicyCoverage;

public sealed record GetPolicyCoverageQuery(Guid PolicyId) : IRequest<PolicyCoverage?>;

public sealed record PolicyCoverage(Guid PolicyId, IReadOnlyList<string> CoverageTypes);

internal sealed class GetPolicyCoverageHandler(IReferenceDataStore store)
    : IRequestHandler<GetPolicyCoverageQuery, PolicyCoverage?>
{
    public Task<PolicyCoverage?> Handle(GetPolicyCoverageQuery request, CancellationToken cancellationToken) =>
        store.FindPolicyCoverageAsync(request.PolicyId, cancellationToken);
}
