using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Application.Reserves.Notifications;
using ClaimsModule.Application.Reserves.Ports;
using ClaimsModule.Application.Reserves.Services;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Exceptions;
using ClaimsModule.Domain.Reserves;
using ClaimsModule.Domain.Security;
using MediatR;

namespace ClaimsModule.Application.Reserves.Commands.ResolveReserve;

public sealed record ResolveReserveCommand(Guid ClaimId, Guid TransactionId, ReserveDecision Decision,
    string? RejectionReason, string? IdempotencyKey, Guid CorrelationId) : IRequest<ReserveTransaction?>;

public enum ReserveDecision { Approve = 1, Reject, Retract }

public sealed record RejectReserveRequest(string? RejectionReason);

internal sealed class ResolveReserveHandler(IReserveStore reserves, IClaimStore claims, IClaimUnitOfWork unitOfWork,
    ICurrentUser currentUser, TimeProvider clock, ReserveReplays replays, IPublisher publisher)
    : IRequestHandler<ResolveReserveCommand, ReserveTransaction?>
{
    public async Task<ReserveTransaction?> Handle(ResolveReserveCommand command, CancellationToken cancellationToken)
    {
        var user = currentUser.Identity;
        var transaction = await unitOfWork.ExecuteClaimWriteAsync<ReserveTransaction?>(command.ClaimId, async token =>
        {
            var claim = await reserves.FindClaimForUpdateAsync(command.ClaimId, token);
            if (claim is null ||
                await reserves.FindHistoryAsync(claim.Id, command.TransactionId, token) is not { } entry ||
                await reserves.FindComponentAsync(claim.Id, entry.ReserveId, null, token) is not { } component)
            {
                return null;
            }

            var key = ReserveReplayKey.Create(command.IdempotencyKey,
                new { command.TransactionId, command.Decision, command.RejectionReason });
            if (await replays.ReadAsync<ReserveTransaction>(claim.Id, user.UserId, key, token) is { } prior)
            {
                return prior;
            }

            var authority = user.Role switch
            {
                UserRole.Manager => ReserveApprovalAuthority.Manager,
                UserRole.Supervisor => ReserveApprovalAuthority.Supervisor,
                _ => ReserveApprovalAuthority.Automatic
            };
            var now = clock.GetUtcNow();
            claim.RecordActivity(user.UserId, now);
            await unitOfWork.SaveAsync(token);

            var previousBalance = component.CurrentAmount;
            switch (command.Decision)
            {
                case ReserveDecision.Approve:
                    claim.EnsureCanSubmitReserve();
                    if (await claims.FindPolicyAsync(claim.PolicyId!.Value, token) is null)
                    {
                        throw new ClaimRuleViolation("PolicyId", "Link a policy before approving a reserve.");
                    }

                    var total = await reserves.SumApprovedAsync(claim.Id, token);
                    component.Approve(entry, authority, total, claim.ReserveLimitOverrideEnabled, user.UserId, now);
                    entry.CapturePostingCorrelation(command.CorrelationId);
                    break;
                case ReserveDecision.Reject:
                    entry.Reject(authority, user.UserId, now, command.RejectionReason);
                    break;
                case ReserveDecision.Retract:
                    entry.Retract(user.UserId, now);
                    break;
                default:
                    throw new ClaimRuleViolation("Decision", "Select a valid reserve decision.");
            }

            var result = ReserveTransaction.From(entry, component.ComponentType);
            await publisher.Publish(new ReserveResolved(claim.OrganizationEntityId, claim.Id, user.UserId, now,
                command.CorrelationId, command.Decision, previousBalance, component.CurrentAmount, result), token);
            replays.Record(claim.Id, user.UserId, now, key, result);
            await unitOfWork.SaveAsync(token);
            return result;
        }, cancellationToken);

        await ReservePostingReady.RequestAsync(publisher, user.OrganizationEntityId, command.ClaimId, transaction,
            cancellationToken);
        return transaction;
    }
}
