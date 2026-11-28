using ClaimsModule.Application.Documents.Ports;
using MediatR;

namespace ClaimsModule.Application.Documents.Queries.DownloadLocalClaimDocument;

public sealed record DownloadLocalClaimDocumentQuery(Guid ClaimId, Guid DocumentId) : IRequest<LocalClaimDocument?>;

public sealed record LocalClaimDocument(string FileName, string ContentType, Stream Content);

internal sealed class DownloadLocalClaimDocumentHandler(IClaimDocumentStore documents, IStorageService storage)
    : IRequestHandler<DownloadLocalClaimDocumentQuery, LocalClaimDocument?>
{
    public async Task<LocalClaimDocument?> Handle(DownloadLocalClaimDocumentQuery query, CancellationToken cancellationToken)
    {
        var row = await documents.FindAsync(query.ClaimId, query.DocumentId, cancellationToken);
        if (row is null || storage is not ILocalDocumentStorage localStorage ||
            localStorage.ProviderKey != row.StorageProvider || localStorage.OpenLocalRead(row.StorageKey) is not { } content)
        {
            return null;
        }

        return new LocalClaimDocument(row.FileName, row.ContentType, content);
    }
}
