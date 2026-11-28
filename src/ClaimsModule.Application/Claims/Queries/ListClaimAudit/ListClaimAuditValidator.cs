using FluentValidation;

namespace ClaimsModule.Application.Claims.Queries.ListClaimAudit;

internal sealed class ListClaimAuditValidator : AbstractValidator<ListClaimAuditQuery>
{
    public ListClaimAuditValidator()
    {
        RuleFor(query => query.Page).GreaterThanOrEqualTo(1)
            .Must((query, page) => (page - 1L) * query.PageSize <= int.MaxValue)
            .WithMessage("The requested page is too large.");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
    }
}
