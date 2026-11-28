namespace ClaimsModule.Application.Documents.Ports;

public interface ILocalDocumentLinks
{
    string? Create(Guid claimId, Guid documentId);
}
