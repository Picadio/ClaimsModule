using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Application.Reserves.Ports;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Reserves;
using MediatR;

namespace ClaimsModule.Application.Reserves.Queries.GetClaimReserves;

public sealed record GetClaimReservesQuery(Guid ClaimId) : IRequest<ClaimReserveLedger?>;

public sealed record ClaimReserveLedger(Guid ClaimId, decimal TotalReserves, IReadOnlyList<ReserveComponentLedger> Components)
{
    public bool ReserveLimitOverrideEnabled { get; init; }
}

public sealed record ReserveComponentLedger(Guid Id, ReserveComponentType Component, decimal CurrentAmount,
    decimal PendingAmount, bool HasApprovedTransaction, ReserveApprovalStatus? ApprovalStatus,
    IReadOnlyList<ReserveTransaction> History)
    : ReserveBalance(Id, Component, CurrentAmount, PendingAmount, HasApprovedTransaction, ApprovalStatus);

internal sealed class GetClaimReservesHandler(IReserveStore store, IUserStore users, ICurrentUser actor)
    : IRequestHandler<GetClaimReservesQuery, ClaimReserveLedger?>
{
    public async Task<ClaimReserveLedger?> Handle(GetClaimReservesQuery query, CancellationToken cancellationToken)
    {
        var ledger = await store.ReadLedgerAsync(query.ClaimId, cancellationToken);
        if (ledger is null)
        {
            return null;
        }

        var history = ledger.History.ToLookup(entry => entry.ReserveId);
        var approverIds = ledger.History.Select(entry => entry.ApprovedByUserId).OfType<Guid>().Distinct().ToArray();
        var approvers = approverIds.Length == 0 ? new Dictionary<Guid, string>() :
            await users.FindDisplayNamesAsync(actor.Identity.OrganizationEntityId, approverIds, cancellationToken);
        var components = ledger.Balances.Select(balance => new ReserveComponentLedger(balance.Id, balance.Component,
            balance.CurrentAmount, balance.PendingAmount, balance.HasApprovedTransaction, balance.ApprovalStatus,
            history[balance.Id].Select(entry => ReserveTransaction.From(entry, balance.Component) with
            {
                ApprovedByDisplayName = entry.ApprovedByUserId is Guid approver ? approvers.GetValueOrDefault(approver) : null
            }).ToArray())).ToArray();
        return new ClaimReserveLedger(query.ClaimId, components.Sum(component => component.CurrentAmount), components)
        {
            ReserveLimitOverrideEnabled = ledger.ReserveLimitOverrideEnabled
        };
    }
}
