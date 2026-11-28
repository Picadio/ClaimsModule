using FluentValidation;

namespace ClaimsModule.Application.Reserves.Commands.RetryReservePosting;

internal sealed class RetryReservePostingValidator : AbstractValidator<RetryReservePostingCommand>
{
    public RetryReservePostingValidator()
    {
        RuleFor(command => command.IdempotencyKey).MaximumLength(255)
            .Must(key => key is null || !string.IsNullOrWhiteSpace(key))
            .WithMessage("Idempotency-Key cannot be blank.");
    }
}
