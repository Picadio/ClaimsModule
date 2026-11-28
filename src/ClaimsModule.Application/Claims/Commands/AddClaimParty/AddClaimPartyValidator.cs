using ClaimsModule.Application.Claims.Validation;
using FluentValidation;

namespace ClaimsModule.Application.Claims.Commands.AddClaimParty;

internal sealed class AddClaimPartyValidator : AbstractValidator<AddClaimPartyCommand>
{
    public AddClaimPartyValidator()
    {
        RuleFor(command => command.Request).SetValidator(new PartyValidator());
        RuleFor(command => command.IdempotencyKey).OptionalKey();
    }
}
