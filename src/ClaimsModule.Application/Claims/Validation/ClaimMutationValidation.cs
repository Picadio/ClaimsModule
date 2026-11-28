using FluentValidation;

namespace ClaimsModule.Application.Claims.Validation;

internal static class ClaimMutationValidation
{
    public static void OptionalKey<T>(this IRuleBuilder<T, string?> rule) =>
        rule.MaximumLength(255).Must(key => key is null || !string.IsNullOrWhiteSpace(key))
            .WithMessage("Idempotency-Key cannot be blank.");
}
