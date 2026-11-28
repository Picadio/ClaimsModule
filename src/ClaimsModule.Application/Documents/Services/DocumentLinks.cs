using ClaimsModule.Application.Documents.Contracts;
using ClaimsModule.Application.Documents.Ports;
using ClaimsModule.Domain.Claims;

namespace ClaimsModule.Application.Documents.Services;

internal sealed class DocumentLinks(IStorageService storage, ILocalDocumentLinks localLinks, TimeProvider clock)
{
    public ClaimDocumentDto Create(ClaimDocument document) =>
        new(document.Id, document.FileName, document.DocumentType, document.ContentType, document.SizeBytes,
            document.Notes, document.CreatedAt, document.CreatedByUserId, ReadLink(document));

    private string? ReadLink(ClaimDocument document)
    {
        if (document.StorageProvider != storage.ProviderKey)
        {
            return null;
        }

        return storage is ILocalDocumentStorage
            ? localLinks.Create(document.ClaimId, document.Id)
            : storage.CreateReadLink(document.StorageKey, clock.GetUtcNow().AddHours(1))?.AbsoluteUri;
    }
}
