using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using ClaimsModule.Application.Documents.Ports;
using ClaimsModule.Application.Documents.Validation;
using ClaimsModule.Application.Exceptions;
using Microsoft.Extensions.Logging;

namespace ClaimsModule.Infrastructure.Storage;

internal sealed class AzureBlobStorageService(BlobContainerClient container, ILogger<AzureBlobStorageService> logger)
    : IStorageService
{
    private const string UploadOwner = "claimupload";

    public string ProviderKey => nameof(DocumentStorageProvider.AzureBlob);

    public async Task UploadAsync(string key, ValidatedDocumentFile file, Stream content, CancellationToken cancellationToken)
    {
        try
        {
            var blob = container.GetBlobClient(key);
            if (!blob.CanGenerateSasUri)
            {
                throw new DocumentStorageUnavailableException("Azure document storage cannot sign download links.");
            }

            await container.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: cancellationToken);
            var access = await container.GetAccessPolicyAsync(cancellationToken: cancellationToken);
            if (access.Value.BlobPublicAccess != PublicAccessType.None)
            {
                throw new DocumentStorageUnavailableException("The claim documents container must be private.");
            }

            var owner = Guid.NewGuid().ToString("N");
            try
            {
                await blob.UploadAsync(content, new BlobUploadOptions
                {
                    Conditions = new BlobRequestConditions { IfNoneMatch = ETag.All },
                    Metadata = new Dictionary<string, string> { [UploadOwner] = owner },
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = file.ContentType,
                        ContentDisposition = $"attachment; filename=\"{file.FileName}\""
                    }
                }, cancellationToken);
            }
            catch
            {
                await DeleteOwnedBlobAsync(blob, owner);
                throw;
            }
        }
        catch (RequestFailedException)
        {
            throw new DocumentStorageUnavailableException("Azure document storage is unavailable.");
        }
    }

    public Task DeleteAsync(string key, CancellationToken cancellationToken) =>
        container.GetBlobClient(key).DeleteIfExistsAsync(cancellationToken: cancellationToken);

    public Uri CreateReadLink(string key, DateTimeOffset expiresAt)
    {
        var blob = container.GetBlobClient(key);
        if (!blob.CanGenerateSasUri)
        {
            throw new DocumentStorageUnavailableException("Azure document storage cannot sign download links.");
        }

        var sas = new BlobSasBuilder(BlobSasPermissions.Read, expiresAt)
        {
            BlobContainerName = container.Name,
            BlobName = key,
            Resource = "b",
            Protocol = SasProtocol.Https
        };
        return blob.GenerateSasUri(sas);
    }

    private async Task DeleteOwnedBlobAsync(BlobClient blob, string owner)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        try
        {
            BlobProperties properties;
            try
            {
                properties = (await blob.GetPropertiesAsync(cancellationToken: timeout.Token)).Value;
            }
            catch (RequestFailedException exception) when (exception.Status == 404)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(200), timeout.Token);
                properties = (await blob.GetPropertiesAsync(cancellationToken: timeout.Token)).Value;
            }

            if (properties.Metadata.TryGetValue(UploadOwner, out var storedOwner) && storedOwner == owner)
            {
                await blob.DeleteIfExistsAsync(conditions: new BlobRequestConditions { IfMatch = properties.ETag },
                    cancellationToken: timeout.Token);
            }
        }
        catch (RequestFailedException exception) when (exception.Status is 404 or 412)
        {
            // There is no owned object at the observed version to delete.
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Azure could not confirm cleanup for an interrupted claim document upload.");
        }
    }
}
