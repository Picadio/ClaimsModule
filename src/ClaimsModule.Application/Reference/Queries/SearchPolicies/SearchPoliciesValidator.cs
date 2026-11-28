using FluentValidation;

namespace ClaimsModule.Application.Reference.Queries.SearchPolicies;

internal sealed class SearchPoliciesValidator : AbstractValidator<SearchPoliciesQuery>
{
    public SearchPoliciesValidator()
    {
        RuleFor(query => query.Q).MaximumLength(255);
    }
}
