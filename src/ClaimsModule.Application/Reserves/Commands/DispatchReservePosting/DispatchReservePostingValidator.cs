using FluentValidation;

namespace ClaimsModule.Application.Reserves.Commands.DispatchReservePosting;

internal sealed class DispatchReservePostingValidator : AbstractValidator<DispatchReservePostingCommand>
{
    public DispatchReservePostingValidator()
    {
        RuleFor(command => command.Target).NotNull().SetValidator(new ReservePostingTargetValidator());
    }
}
