using AutoMapper;
using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Claims.Services;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Claims;
using MediatR;

namespace ClaimsModule.Application.Claims.Commands.AddClaimParty;

public sealed record AddClaimPartyCommand(Guid ClaimId, PartyDetails Request, string? IdempotencyKey, Guid CorrelationId)
    : IRequest<ClaimPartyDto?>;

internal sealed class AddClaimPartyHandler(IClaimLifecycleStore store, IClaimUnitOfWork unitOfWork, ICurrentUser user,
    ClaimMutationReplays replays, IMapper mapper, IAuditLogService audit, TimeProvider clock)
    : IRequestHandler<AddClaimPartyCommand, ClaimPartyDto?>
{
    public Task<ClaimPartyDto?> Handle(AddClaimPartyCommand command, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteClaimWriteAsync<ClaimPartyDto?>(command.ClaimId, async token =>
        {
            var claim = await store.FindForUpdateAsync(command.ClaimId, token);
            if (claim is null)
            {
                return null;
            }

            var actor = user.Identity.UserId;
            var key = ClaimMutationKey.Create(command.IdempotencyKey, new { Action = "AddParty", command.Request });
            if (await replays.ReadAsync<ClaimPartyDto>(claim.Id, actor, key, token) is { } prior)
            {
                return prior;
            }

            var now = clock.GetUtcNow();
            var party = claim.AddParty(command.Request, actor, now);
            await unitOfWork.SaveAsync(token);
            audit.Append(ClaimAuditEvent.PartyAdded(claim, party, actor, now, command.CorrelationId));
            var result = mapper.Map<ClaimPartyDto>(party);
            replays.Record(claim.Id, actor, now, key, result);
            await unitOfWork.SaveAsync(token);
            return result;
        }, cancellationToken);
}
