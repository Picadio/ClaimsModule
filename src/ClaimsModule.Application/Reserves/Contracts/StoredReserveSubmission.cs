namespace ClaimsModule.Application.Reserves.Contracts;

public sealed record StoredReserveSubmission(Guid ClaimId, Guid ActorId, DateTimeOffset OccurredAt, string KeyHash,
    string RequestHash, string ResponseJson);
