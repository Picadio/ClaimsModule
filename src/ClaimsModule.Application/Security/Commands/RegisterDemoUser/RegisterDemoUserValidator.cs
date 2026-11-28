using ClaimsModule.Application.Claims.Validation;
using ClaimsModule.Domain.Security;
using FluentValidation;

namespace ClaimsModule.Application.Security.Commands.RegisterDemoUser;

internal sealed class RegisterDemoUserValidator : AbstractValidator<RegisterDemoUserCommand>
{
    public RegisterDemoUserValidator()
    {
        RuleFor(command => command.Request.Username).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(64)
            .Must(name => name.Trim().All(character => char.IsAsciiLetterOrDigit(character) || character is '.' or '_' or '-'))
            .WithMessage("Use only letters A-Z, digits, dots, underscores or hyphens.");
        RuleFor(command => command.Request.Password).NotEmpty().Length(8, 256);
        RuleFor(command => command.Request.Role)
            .Must(role => UserRoleNames.FromName(role) != UserRole.Unknown)
            .WithMessage("Select handler, supervisor or manager.");
        RuleFor(command => command.IdempotencyKey).OptionalKey();
    }
}
