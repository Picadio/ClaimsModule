using Azure.Storage.Blobs;
using ClaimsModule.Application.Documents.Ports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ClaimsModule.Infrastructure.Storage;

public static class ClaimDocumentStorage
{
    public static IServiceCollection AddClaimDocumentStorage(this IServiceCollection services,
        DocumentStorageProvider provider, string? blobConnection, string localRoot)
    {
        return services.AddSingleton<IStorageService>(serviceProvider => provider switch
        {
            DocumentStorageProvider.AzureBlob when !string.IsNullOrWhiteSpace(blobConnection) =>
                new AzureBlobStorageService(new BlobContainerClient(blobConnection, "claim-documents"),
                    serviceProvider.GetRequiredService<ILogger<AzureBlobStorageService>>()),
            DocumentStorageProvider.LocalFileSystem => new LocalFileSystemStorageService(localRoot),
            _ => new UnavailableStorageService()
        });
    }
}
