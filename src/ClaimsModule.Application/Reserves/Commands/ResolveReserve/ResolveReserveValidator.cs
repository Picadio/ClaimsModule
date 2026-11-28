using FluentValidation;

namespace ClaimsModule.Application.Reserves.Commands.ResolveReserve;

internal sealed class ResolveReserveValidator : AbstractValidator<ResolveReserveCommand>
{
    public ResolveReserveValidator()
    {
        RuleFor(command => command.Decision).IsInEnum();
        RuleFor(command => command.RejectionReason).NotEmpty().When(command => command.Decision == ReserveDecision.Reject);
        RuleFor(command => command.IdempotencyKey).MaximumLength(255)
            .Must(key => key is null || !string.IsNullOrWhiteSpace(key))
            .WithMessage("Idempotency-Key cannot be blank.");
    }
}
