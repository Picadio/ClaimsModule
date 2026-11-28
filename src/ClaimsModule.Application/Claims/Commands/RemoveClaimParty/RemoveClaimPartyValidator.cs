using ClaimsModule.Application.Claims.Validation;
using FluentValidation;

namespace ClaimsModule.Application.Claims.Commands.RemoveClaimParty;

internal sealed class RemoveClaimPartyValidator : AbstractValidator<RemoveClaimPartyCommand>
{
    public RemoveClaimPartyValidator() => RuleFor(command => command.IdempotencyKey).OptionalKey();
}
