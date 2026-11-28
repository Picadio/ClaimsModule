using ClaimsModule.Application.Claims.Commands.ChangeClaimStatus;
using ClaimsModule.Application.Claims.Commands.CreateClaim;

namespace ClaimsModule.Application.Claims.Contracts;

public sealed record StoredClaimSubmission(Guid UserId, string KeyHash, string RequestHash, CreatedClaim Response);

public sealed record StoredClaimMutation(Guid ClaimId, Guid ActorId, DateTimeOffset OccurredAt, string KeyHash,
    string RequestHash, string ResponseJson);

public sealed record StoredStatusChange(Guid ActorId, DateTimeOffset OccurredAt, string KeyHash, string RequestHash,
    ClaimStatusResult Response);
