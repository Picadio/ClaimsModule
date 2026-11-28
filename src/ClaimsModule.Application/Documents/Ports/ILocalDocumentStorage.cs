namespace ClaimsModule.Application.Documents.Ports;

public interface ILocalDocumentStorage : IStorageService
{
    Stream? OpenLocalRead(string key);
}
