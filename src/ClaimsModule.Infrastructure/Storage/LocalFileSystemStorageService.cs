using ClaimsModule.Application.Documents.Ports;
using ClaimsModule.Application.Documents.Validation;

namespace ClaimsModule.Infrastructure.Storage;

public sealed class LocalFileSystemStorageService(string root) : ILocalDocumentStorage
{
    private readonly string root = Path.GetFullPath(root);

    public string ProviderKey => nameof(DocumentStorageProvider.LocalFileSystem);

    public async Task UploadAsync(string key, ValidatedDocumentFile file, Stream content, CancellationToken cancellationToken)
    {
        var path = Resolve(key);
        var created = false;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await using var destination = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920,
                FileOptions.Asynchronous);
            created = true;
            await content.CopyToAsync(destination, cancellationToken);
        }
        catch
        {
            if (created)
            {
                File.Delete(path);
            }

            throw;
        }
    }

    public Task DeleteAsync(string key, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        File.Delete(Resolve(key));
        return Task.CompletedTask;
    }

    public Uri? CreateReadLink(string key, DateTimeOffset expiresAt) => null;

    public Stream? OpenLocalRead(string key)
    {
        try
        {
            return new FileStream(Resolve(key), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
    }

    private string Resolve(string key)
    {
        var parts = key.Split('/');
        if (parts.Length != 3 || !Guid.TryParseExact(parts[0], "D", out _) || !Guid.TryParseExact(parts[1], "D", out _) ||
            parts[2] is "" or "." or ".." || !parts[2].All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.'))
        {
            throw new ArgumentException("The claim document storage key is invalid.", nameof(key));
        }

        return Path.Combine(root, parts[0], parts[1], parts[2]);
    }
}
