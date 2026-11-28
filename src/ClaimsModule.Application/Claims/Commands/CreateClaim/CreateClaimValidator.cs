using ClaimsModule.Application.Claims.Validation;
using FluentValidation;

namespace ClaimsModule.Application.Claims.Commands.CreateClaim;

internal sealed class CreateClaimValidator : AbstractValidator<CreateClaimCommand>
{
    public CreateClaimValidator(TimeProvider clock)
    {
        RuleFor(command => command.IdempotencyKey)
            .MaximumLength(128)
            .Must(key => key is null || !string.IsNullOrWhiteSpace(key))
            .WithMessage("Idempotency-Key cannot be blank.");
        RuleFor(command => command.Request).SetValidator(new FnolRequestValidator(clock));
    }
}
