using ClaimsModule.Application.Documents.Ports;
using ClaimsModule.Application.Documents.Validation;
using ClaimsModule.Application.Exceptions;

namespace ClaimsModule.Infrastructure.Storage;

internal sealed class UnavailableStorageService : IStorageService
{
    public string ProviderKey => nameof(DocumentStorageProvider.Unavailable);

    public Task UploadAsync(string key, ValidatedDocumentFile file, Stream content, CancellationToken cancellationToken) =>
        throw new DocumentStorageUnavailableException("Configure a claim document storage provider.");

    public Task DeleteAsync(string key, CancellationToken cancellationToken) => Task.CompletedTask;

    public Uri? CreateReadLink(string key, DateTimeOffset expiresAt) => null;
}
