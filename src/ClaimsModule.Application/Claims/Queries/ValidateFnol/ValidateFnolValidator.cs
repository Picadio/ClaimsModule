using ClaimsModule.Application.Claims.Validation;
using FluentValidation;

namespace ClaimsModule.Application.Claims.Queries.ValidateFnol;

internal sealed class ValidateFnolValidator : AbstractValidator<ValidateFnolQuery>
{
    public ValidateFnolValidator(TimeProvider clock) =>
        RuleFor(query => query.Request).SetValidator(new FnolRequestValidator(clock));
}
