using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Claims.Services;
using ClaimsModule.Application.Security.Ports;
using MediatR;

namespace ClaimsModule.Application.Claims.Commands.UpdateClaimNotes;

public sealed record UpdateClaimNotesCommand(Guid ClaimId, UpdateClaimNotesRequest Request,
    string? IdempotencyKey, Guid CorrelationId) : IRequest<ClaimNotesResult?>;

public sealed record UpdateClaimNotesRequest(string? Notes);

public sealed record ClaimNotesResult(Guid ClaimId, string? Notes);

internal sealed class UpdateClaimNotesHandler(IClaimStore claims, IClaimUnitOfWork unitOfWork, ICurrentUser user,
    ClaimMutationReplays replays, IAuditLogService audit, TimeProvider clock)
    : IRequestHandler<UpdateClaimNotesCommand, ClaimNotesResult?>
{
    public Task<ClaimNotesResult?> Handle(UpdateClaimNotesCommand command, CancellationToken cancellationToken) =>
        unitOfWork.ExecuteClaimWriteAsync<ClaimNotesResult?>(command.ClaimId, async token =>
        {
            var claim = await claims.FindForWriteAsync(command.ClaimId, token);
            if (claim is null)
            {
                return null;
            }

            var actor = user.Identity.UserId;
            var key = ClaimMutationKey.Create(command.IdempotencyKey, new { Action = "UpdateNotes", command.Request });
            if (await replays.ReadAsync<ClaimNotesResult>(claim.Id, actor, key, token) is { } prior)
            {
                return prior;
            }

            var previous = claim.Notes;
            var now = clock.GetUtcNow();
            if (claim.SetNotes(command.Request.Notes, actor, now))
            {
                await unitOfWork.SaveAsync(token);
                audit.Append(new ClaimAuditEvent(claim.OrganizationEntityId, claim.Id, actor, now, command.CorrelationId,
                    "CLAIM_NOTES_UPDATED", "The claim notes were updated.", new { Notes = previous }, new { claim.Notes }));
            }

            var result = new ClaimNotesResult(claim.Id, claim.Notes);
            replays.Record(claim.Id, actor, now, key, result);
            await unitOfWork.SaveAsync(token);
            return result;
        }, cancellationToken);
}
