using ClaimsModule.Domain.Reserves;

namespace ClaimsModule.Application.Reserves.Contracts;

public sealed record ReserveLedgerData(IReadOnlyList<ReserveBalance> Balances, IReadOnlyList<ReserveHistory> History,
    bool ReserveLimitOverrideEnabled);

public record ReserveBalance(Guid Id, ReserveComponentType Component, decimal CurrentAmount, decimal PendingAmount,
    bool HasApprovedTransaction, ReserveApprovalStatus? ApprovalStatus)
{
    public ReserveComponentStatus Status => HasApprovedTransaction && CurrentAmount == 0
        ? ReserveComponentStatus.Closed
        : ReserveComponentStatus.Active;
}

public enum ReserveComponentStatus { Active, Closed }
