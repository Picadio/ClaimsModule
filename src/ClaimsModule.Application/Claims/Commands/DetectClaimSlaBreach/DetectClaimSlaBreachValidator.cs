using FluentValidation;

namespace ClaimsModule.Application.Claims.Commands.DetectClaimSlaBreach;

internal sealed class DetectClaimSlaBreachValidator : AbstractValidator<DetectClaimSlaBreachCommand>
{
    public DetectClaimSlaBreachValidator()
    {
        RuleFor(command => command.ClaimId).NotEmpty();
        RuleFor(command => command.Now).NotEmpty();
        RuleFor(command => command.CorrelationId).NotEmpty();
    }
}
