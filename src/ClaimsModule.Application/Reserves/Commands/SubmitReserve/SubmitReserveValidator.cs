using ClaimsModule.Domain.Reserves;
using FluentValidation;

namespace ClaimsModule.Application.Reserves.Commands.SubmitReserve;

internal sealed class SubmitReserveValidator : AbstractValidator<SubmitReserveCommand>
{
    public SubmitReserveValidator()
    {
        RuleFor(command => command.Request.Component).NotNull().IsInEnum()
            .When(command => !command.ReserveId.HasValue);
        RuleFor(command => command.Request.TransactionType).IsInEnum();
        RuleFor(command => command.Request.ReplacesRejectedTransactionId).NotEqual(Guid.Empty);
        RuleFor(command => command.Request.TransactionType).NotEqual(ReserveTransactionType.Add)
            .When(command => command.ReserveId.HasValue);
        RuleFor(command => command.Request.Amount).NotEqual(0m).PrecisionScale(19, 4, true);
        RuleFor(command => command.Request.ChangeReason).NotEmpty()
            .Must(reason => reason is null || reason.Trim().Length <= ClaimReserveComponent.ChangeReasonMaximumLength)
            .WithMessage("ChangeReason cannot exceed 500 characters.");
        RuleFor(command => command.IdempotencyKey).MaximumLength(255)
            .Must(key => key is null || !string.IsNullOrWhiteSpace(key))
            .WithMessage("Idempotency-Key cannot be blank.");
    }
}
