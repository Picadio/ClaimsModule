namespace ClaimsModule.Application.Documents.Validation;

public sealed record ValidatedDocumentFile(string FileName, string ContentType, long SizeBytes, string Sha256);
