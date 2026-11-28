using ClaimsModule.Application.Reference.Queries.GetPolicyCoverage;
using ClaimsModule.Application.Reference.Queries.ListCauseOfLossCodes;
using ClaimsModule.Application.Reference.Queries.SearchPolicies;

namespace ClaimsModule.Application.Reference.Ports;

public interface IReferenceDataStore
{
    Task<IReadOnlyList<PolicySearchResult>> SearchPoliciesAsync(string? search, CancellationToken cancellationToken);
    Task<PolicyCoverage?> FindPolicyCoverageAsync(Guid policyId, CancellationToken cancellationToken);
    Task<IReadOnlyList<CauseOfLossCode>> ListCauseOfLossCodesAsync(string? perilCategory,
        CancellationToken cancellationToken);
}
