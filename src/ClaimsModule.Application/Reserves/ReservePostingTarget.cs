namespace ClaimsModule.Application.Reserves;

public sealed record ReservePostingTarget(Guid OrganizationId, Guid ClaimId, Guid TransactionId, string PostingKey);
