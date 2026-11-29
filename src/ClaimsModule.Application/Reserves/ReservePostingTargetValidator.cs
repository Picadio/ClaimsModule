using FluentValidation;

namespace ClaimsModule.Application.Reserves;

internal sealed class ReservePostingTargetValidator : AbstractValidator<ReservePostingTarget>
{
    public ReservePostingTargetValidator()
    {
        RuleFor(target => target.OrganizationId).NotEmpty();
        RuleFor(target => target.ClaimId).NotEmpty();
        RuleFor(target => target.TransactionId).NotEmpty();
        RuleFor(target => target.PostingKey).NotEmpty();
    }
}
