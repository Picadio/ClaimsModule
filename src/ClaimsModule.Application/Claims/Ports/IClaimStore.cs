using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Queries.ListClaims;
using ClaimsModule.Domain.Claims;

namespace ClaimsModule.Application.Claims.Ports;

public interface IClaimStore
{
    Task<Claim?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<Claim?> FindForWriteAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Guid>> ListSlaCandidatesAsync(DateTimeOffset now, Guid? afterId, int pageSize,
        CancellationToken cancellationToken);
    Task<ClaimPage> ListAsync(ListClaimsQuery query, IReadOnlyList<Guid>? handlerIds, CancellationToken cancellationToken);
    Task<LinkedPolicy?> FindPolicyAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> IsCauseActiveAsync(string code, CancellationToken cancellationToken);
    Task<int> NextSequenceAsync(int year, CancellationToken cancellationToken);
    Task<StoredClaimSubmission?> FindSubmissionAsync(Guid userId, string keyHash, CancellationToken cancellationToken);
    void Add(Claim claim);
    void AddSubmission(StoredClaimSubmission submission);
}
