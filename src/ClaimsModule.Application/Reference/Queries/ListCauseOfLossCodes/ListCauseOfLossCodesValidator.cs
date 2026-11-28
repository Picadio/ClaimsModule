using FluentValidation;

namespace ClaimsModule.Application.Reference.Queries.ListCauseOfLossCodes;

internal sealed class ListCauseOfLossCodesValidator : AbstractValidator<ListCauseOfLossCodesQuery>
{
    public ListCauseOfLossCodesValidator()
    {
        RuleFor(query => query.PerilCategory).MaximumLength(50);
    }
}
