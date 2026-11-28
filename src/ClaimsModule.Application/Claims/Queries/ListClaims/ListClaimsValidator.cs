using FluentValidation;

namespace ClaimsModule.Application.Claims.Queries.ListClaims;

internal sealed class ListClaimsValidator : AbstractValidator<ListClaimsQuery>
{
    public ListClaimsValidator()
    {
        RuleFor(query => query.Page).GreaterThanOrEqualTo(1)
            .Must((query, page) => (page - 1L) * query.PageSize <= int.MaxValue)
            .WithMessage("The requested page is too large.");
        RuleFor(query => query.PageSize).InclusiveBetween(1, 100);
        RuleForEach(query => query.Status!).IsInEnum();
        RuleFor(query => query.DateTo).Must((query, dateTo) => !(dateTo < query.DateFrom))
            .WithMessage("DateTo must be on or after DateFrom.");
        RuleFor(query => query.AssignedHandlerName).MaximumLength(255);
        RuleFor(query => query.CauseOfLossCode).MaximumLength(50);
        RuleFor(query => query.Search).MaximumLength(255);
    }
}
