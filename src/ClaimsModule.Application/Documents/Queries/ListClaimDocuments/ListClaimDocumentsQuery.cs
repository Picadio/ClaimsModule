using ClaimsModule.Application.Documents.Contracts;
using ClaimsModule.Application.Documents.Ports;
using ClaimsModule.Application.Documents.Services;
using MediatR;

namespace ClaimsModule.Application.Documents.Queries.ListClaimDocuments;

public sealed record ListClaimDocumentsQuery(Guid ClaimId) : IRequest<IReadOnlyList<ClaimDocumentDto>?>;

internal sealed class ListClaimDocumentsHandler(IClaimDocumentStore documents, DocumentLinks links)
    : IRequestHandler<ListClaimDocumentsQuery, IReadOnlyList<ClaimDocumentDto>?>
{
    public async Task<IReadOnlyList<ClaimDocumentDto>?> Handle(ListClaimDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        var rows = await documents.ListAsync(query.ClaimId, cancellationToken);
        return rows?.Select(links.Create).ToArray();
    }
}
