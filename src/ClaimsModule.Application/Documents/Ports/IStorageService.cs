using ClaimsModule.Application.Documents.Validation;

namespace ClaimsModule.Application.Documents.Ports;

public interface IStorageService
{
    string ProviderKey { get; }
    Task UploadAsync(string key, ValidatedDocumentFile file, Stream content, CancellationToken cancellationToken);
    Task DeleteAsync(string key, CancellationToken cancellationToken);
    Uri? CreateReadLink(string key, DateTimeOffset expiresAt);
}
