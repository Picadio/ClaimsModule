namespace ClaimsModule.Application.Documents.Contracts;

public sealed record ClaimDocumentDto(Guid Id, string FileName, string DocumentType, string ContentType, long SizeBytes,
    string? Notes, DateTimeOffset CreatedAt, Guid? UploadedByUserId, string? DownloadUrl);
