using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Application.Reserves.Notifications;
using ClaimsModule.Application.Reserves.Ports;
using ClaimsModule.Domain.Claims;
using ClaimsModule.Domain.Exceptions;
using ClaimsModule.Domain.Reserves;
using MediatR;

namespace ClaimsModule.Application.Reserves.Services;

internal sealed class ReserveWriter(IReserveStore store, IClaimUnitOfWork unitOfWork, IPublisher publisher)
{
    public static ReserveChange InitialChange(decimal amount) => new(ReserveTransactionType.Add, amount, "Initial reserve at FNOL.");

    public async Task<ReserveTransaction> SubmitAsync(Claim claim, ClaimReserveComponent? component,
        ReserveComponentType componentType, ReserveChange change, Guid actorId, DateTimeOffset occurredAt,
        Guid correlationId, int auditPosition, CancellationToken cancellationToken, ReserveHistory? replaces = null)
    {
        claim.EnsureCanSubmitReserve();
        if (component is null && change.TransactionType != ReserveTransactionType.Add)
        {
            throw new ClaimRuleViolation("TransactionType", "Open the component before adjusting or reversing it.");
        }

        if (component is null)
        {
            component = new ClaimReserveComponent(claim.OrganizationEntityId, claim.Id, componentType, actorId, occurredAt);
            store.AddComponent(component);
            await unitOfWork.SaveAsync(cancellationToken);
        }

        var currentTotal = await store.SumApprovedAsync(claim.Id, cancellationToken);
        var hasPendingAdd = change.TransactionType == ReserveTransactionType.Add &&
            await store.HasPendingAddAsync(claim.Id, component.Id, cancellationToken);
        var entry = component.Submit(change, currentTotal, hasPendingAdd, actorId, occurredAt,
            claim.ReserveLimitOverrideEnabled, replaces);
        entry.CapturePostingCorrelation(correlationId);
        store.AddHistory(entry);
        await unitOfWork.SaveAsync(cancellationToken);

        var result = ReserveTransaction.From(entry, componentType);
        await publisher.Publish(new ReserveSubmitted(claim.OrganizationEntityId, claim.Id, correlationId,
            auditPosition, result), cancellationToken);
        return result;
    }
}
