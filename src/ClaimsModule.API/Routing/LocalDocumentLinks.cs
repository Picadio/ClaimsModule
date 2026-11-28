using ClaimsModule.API.Controllers;
using ClaimsModule.Application.Documents.Ports;

namespace ClaimsModule.API.Routing;

internal sealed class LocalDocumentLinks(LinkGenerator routes) : ILocalDocumentLinks
{
    public string? Create(Guid claimId, Guid documentId) =>
        routes.GetPathByName(DocumentsController.DownloadRouteName,
            new { id = claimId.ToString("D"), documentId = documentId.ToString("D") });
}
