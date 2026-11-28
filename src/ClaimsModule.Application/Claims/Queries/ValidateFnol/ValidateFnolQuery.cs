using AutoMapper;
using ClaimsModule.Application.Claims.Contracts;
using ClaimsModule.Application.Claims.Services;
using ClaimsModule.Application.Reserves.Contracts;
using ClaimsModule.Application.Reserves.Services;
using ClaimsModule.Application.Security.Ports;
using ClaimsModule.Domain.Reserves;
using MediatR;

namespace ClaimsModule.Application.Claims.Queries.ValidateFnol;

public sealed record ValidateFnolQuery(CreateClaimRequest Request) : IRequest<FnolValidationResult>;

public sealed record FnolValidationResult(IReadOnlyList<ClaimWarningDto> Warnings,
    ReserveApprovalStatus? InitialReserveApprovalStatus, ReserveApprovalAuthority? InitialReserveRequiredAuthority);

internal sealed class ValidateFnolHandler(ClaimIntake intake, ICurrentUser user, IMapper mapper, TimeProvider clock)
    : IRequestHandler<ValidateFnolQuery, FnolValidationResult>
{
    public async Task<FnolValidationResult> Handle(ValidateFnolQuery query, CancellationToken cancellationToken)
    {
        var actor = user.Identity;
        var now = clock.GetUtcNow();
        var claim = await intake.PrepareAsync(query.Request, actor, now, sequence: 1, cancellationToken);
        var warnings = mapper.Map<List<ClaimWarningDto>>(claim.Warnings);

        ReserveHistory? reserve = null;
        if (query.Request.InitialReserve is { } initial)
        {
            claim.EnsureCanSubmitReserve();
            var component = new ClaimReserveComponent(claim.OrganizationEntityId, claim.Id, initial.Component!.Value,
                actor.UserId, now);
            reserve = component.Submit(ReserveWriter.InitialChange(initial.Amount), 0, false, actor.UserId, now);
            if (reserve.RequiresManagerOverride)
            {
                warnings.Add(new ClaimWarningDto(ReserveTransaction.LimitWarningCode, "InitialReserve.Amount",
                    ReserveTransaction.LimitWarningMessage));
            }
        }

        return new FnolValidationResult(warnings, reserve?.ApprovalStatus, reserve?.RequiredAuthority);
    }
}
