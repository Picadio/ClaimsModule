using FluentValidation;

namespace ClaimsModule.Application.Reserves.Commands.EnableReserveOverride;

internal sealed class EnableReserveOverrideValidator : AbstractValidator<EnableReserveOverrideCommand>
{
    public EnableReserveOverrideValidator()
    {
        RuleFor(command => command.Request.Reason).NotEmpty();
        RuleFor(command => command.IdempotencyKey).MaximumLength(255)
            .Must(key => key is null || !string.IsNullOrWhiteSpace(key))
            .WithMessage("Idempotency-Key cannot be blank.");
    }
}
