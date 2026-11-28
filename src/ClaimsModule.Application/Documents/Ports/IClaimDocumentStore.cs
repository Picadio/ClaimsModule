using ClaimsModule.Domain.Claims;

namespace ClaimsModule.Application.Documents.Ports;

public interface IClaimDocumentStore
{
    Task<IReadOnlyList<ClaimDocument>?> ListAsync(Guid claimId, CancellationToken cancellationToken);
    Task<ClaimDocument?> FindAsync(Guid claimId, Guid documentId, CancellationToken cancellationToken);
    void Add(ClaimDocument document);
}
