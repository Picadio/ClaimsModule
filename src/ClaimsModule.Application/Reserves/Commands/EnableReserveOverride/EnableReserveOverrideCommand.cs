using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Reserves.Ports;
using ClaimsModule.Application.Reserves.Services;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Exceptions;
using ClaimsModule.Domain.Security;
using MediatR;

namespace ClaimsModule.Application.Reserves.Commands.EnableReserveOverride;

public sealed record EnableReserveOverrideCommand(Guid ClaimId, EnableReserveOverrideRequest Request,
    string? IdempotencyKey, Guid CorrelationId) : IRequest<ReserveOverrideResult?>;

public sealed record EnableReserveOverrideRequest(string? Reason);

public sealed record ReserveOverrideResult(Guid ClaimId, bool ReserveLimitOverrideEnabled);

internal sealed class EnableReserveOverrideHandler(IReserveStore reserves, IClaimStore claims, IClaimUnitOfWork unitOfWork,
    ICurrentUser currentUser, TimeProvider clock, ReserveReplays replays, IPublisher publisher)
    : IRequestHandler<EnableReserveOverrideCommand, ReserveOverrideResult?>
{
    public Task<ReserveOverrideResult?> Handle(EnableReserveOverrideCommand command, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteClaimWriteAsync<ReserveOverrideResult?>(command.ClaimId, async token =>
        {
            var user = currentUser.Identity;
            if (user.Role != UserRole.Manager)
            {
                throw new ClaimRuleViolation("Role", "Only a manager can enable the reserve limit override.");
            }

            var claim = await reserves.FindClaimForUpdateAsync(command.ClaimId, token);
            if (claim is null)
            {
                return null;
            }

            var key = ReserveReplayKey.Create(command.IdempotencyKey, new { Action = "EnableReserveOverride", command.Request });
            if (await replays.ReadAsync<ReserveOverrideResult>(claim.Id, user.UserId, key, token) is { } prior)
            {
                return prior;
            }

            claim.EnsureCanSubmitReserve();
            if (await claims.FindPolicyAsync(claim.PolicyId!.Value, token) is null)
            {
                throw new ClaimRuleViolation("PolicyId", "Link a policy before enabling the reserve limit override.");
            }

            var now = clock.GetUtcNow();
            if (claim.EnableReserveLimitOverride(user.UserId, now))
            {
                await unitOfWork.SaveAsync(token);
                await publisher.Publish(new ReserveOverrideEnabled(claim.OrganizationEntityId, claim.Id, user.UserId, now,
                    command.CorrelationId, command.Request.Reason!.Trim()), token);
            }

            var result = new ReserveOverrideResult(claim.Id, claim.ReserveLimitOverrideEnabled);
            replays.Record(claim.Id, user.UserId, now, key, result);
            await unitOfWork.SaveAsync(token);
            return result;
        }, cancellationToken);
}
