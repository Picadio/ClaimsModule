using FluentValidation;

namespace ClaimsModule.Application.Reserves.Commands.FinishReservePosting;

internal sealed class FinishReservePostingValidator : AbstractValidator<FinishReservePostingCommand>
{
    public FinishReservePostingValidator()
    {
        RuleFor(command => command.Target).NotNull().SetValidator(new ReservePostingTargetValidator());
        RuleFor(command => command.JobId).NotEmpty();
    }
}
