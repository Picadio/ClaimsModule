using AutoMapper;
using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Claims.Services;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Claims;
using MediatR;

namespace ClaimsModule.Application.Claims.Commands.RemoveClaimParty;

public sealed record RemoveClaimPartyCommand(Guid ClaimId, Guid PartyId, string? IdempotencyKey, Guid CorrelationId)
    : IRequest<ClaimPartyDto?>;

internal sealed class RemoveClaimPartyHandler(IClaimLifecycleStore store, IClaimUnitOfWork unitOfWork, ICurrentUser user,
    ClaimMutationReplays replays, IMapper mapper, IAuditLogService audit, TimeProvider clock)
    : IRequestHandler<RemoveClaimPartyCommand, ClaimPartyDto?>
{
    public Task<ClaimPartyDto?> Handle(RemoveClaimPartyCommand command, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteClaimWriteAsync<ClaimPartyDto?>(command.ClaimId, async token =>
        {
            var claim = await store.FindForUpdateAsync(command.ClaimId, token);
            if (claim?.Parties.SingleOrDefault(party => party.Id == command.PartyId) is not { } party)
            {
                return null;
            }

            var actor = user.Identity.UserId;
            var key = ClaimMutationKey.Create(command.IdempotencyKey, new { Action = "RemoveParty", command.PartyId });
            if (await replays.ReadAsync<ClaimPartyDto>(claim.Id, actor, key, token) is { } prior)
            {
                return prior;
            }

            var now = clock.GetUtcNow();
            if (claim.DeactivateParty(party, actor, now))
            {
                await unitOfWork.SaveAsync(token);
                audit.Append(new ClaimAuditEvent(claim.OrganizationEntityId, claim.Id, actor, now, command.CorrelationId,
                    "PARTY_REMOVED", "A claim party was deactivated.", new { IsActive = true },
                    new { Role = party.Role.ToString(), party.IsActive }, party.Id, nameof(ClaimParty)));
            }

            var result = mapper.Map<ClaimPartyDto>(party);
            replays.Record(claim.Id, actor, now, key, result);
            await unitOfWork.SaveAsync(token);
            return result;
        }, cancellationToken);
}
