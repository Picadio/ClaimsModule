namespace ClaimsModule.Application.Reserves.Contracts;

public sealed record ReservePostingCandidate(ReservePostingTarget Target, string? JobId);
