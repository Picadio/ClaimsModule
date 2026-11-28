using FluentValidation;

namespace ClaimsModule.Application.Claims.Commands.ChangeClaimStatus;

internal sealed class ChangeClaimStatusValidator : AbstractValidator<ChangeClaimStatusCommand>
{
    public ChangeClaimStatusValidator()
    {
        RuleFor(command => command.Request.TargetStatus).NotNull().IsInEnum();
        RuleFor(command => command.Request.AssignedHandlerId).NotEqual(Guid.Empty);
        RuleFor(command => command.Request.Reason).MaximumLength(2000);
        RuleFor(command => command.IdempotencyKey).MaximumLength(255)
            .Must(key => key is null || !string.IsNullOrWhiteSpace(key))
            .WithMessage("Idempotency-Key cannot be blank.");
    }
}
