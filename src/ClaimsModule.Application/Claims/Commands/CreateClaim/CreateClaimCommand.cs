using System.Text.Json.Serialization;
using AutoMapper;
using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Ports;
using ClaimsModule.Application.Claims.Services;
using ClaimsModule.Application.Exceptions;
using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Application.Reserves.Notifications;
using ClaimsModule.Application.Reserves.Services;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Claims;
using MediatR;

namespace ClaimsModule.Application.Claims.Commands.CreateClaim;

public sealed record CreateClaimCommand(CreateClaimRequest Request, string? IdempotencyKey, Guid CorrelationId)
    : IRequest<CreatedClaim>;

public sealed record CreatedClaim(Guid Id, string ClaimNumber, ClaimStatus Status, IReadOnlyList<ClaimWarningDto> Warnings)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ReserveTransaction? InitialReserve { get; init; }
}

internal sealed class CreateClaimHandler(IClaimStore store, IClaimUnitOfWork unitOfWork, ICurrentUser currentUser,
    TimeProvider clock, IPublisher publisher, IMapper mapper, ReserveWriter reserveWriter, ClaimIntake intake)
    : IRequestHandler<CreateClaimCommand, CreatedClaim>
{
    public async Task<CreatedClaim> Handle(CreateClaimCommand command, CancellationToken cancellationToken)
    {
        var user = currentUser.Identity;
        var createdClaim = await unitOfWork.ExecuteIntakeAsync(async token =>
        {
            var request = command.Request;
            var keyHash = IdempotencyFingerprint.HashKey(command.IdempotencyKey);
            var requestHash = keyHash is null ? null : IdempotencyFingerprint.HashRequest(request);

            if (keyHash is not null && await store.FindSubmissionAsync(user.UserId, keyHash, token) is { } prior)
            {
                return prior.RequestHash == requestHash ? prior.Response : throw new IdempotencyConflictException();
            }

            var reportedAt = clock.GetUtcNow();
            var sequence = await store.NextSequenceAsync(reportedAt.UtcDateTime.Year, token);
            var claim = await intake.PrepareAsync(request, user, reportedAt, sequence, token);

            store.Add(claim);
            await unitOfWork.SaveAsync(token);
            await publisher.Publish(new ClaimCreatedNotification(claim, claim.CreatedEvent!, command.CorrelationId), token);

            var response = mapper.Map<CreatedClaim>(claim);
            if (request.InitialReserve is { } initial)
            {
                var reserve = await reserveWriter.SubmitAsync(claim, null, initial.Component!.Value,
                    ReserveWriter.InitialChange(initial.Amount),
                    user.UserId, reportedAt, command.CorrelationId, 1 + claim.Warnings.Count + claim.Parties.Count, token);
                response = response with { InitialReserve = reserve };
            }

            if (keyHash is not null)
            {
                store.AddSubmission(new StoredClaimSubmission(user.UserId, keyHash, requestHash!, response));
            }

            await unitOfWork.SaveAsync(token);
            return response;
        }, cancellationToken);

        await ReservePostingReady.RequestAsync(publisher, user.OrganizationEntityId, createdClaim.Id,
            createdClaim.InitialReserve, cancellationToken);
        return createdClaim;
    }
}
