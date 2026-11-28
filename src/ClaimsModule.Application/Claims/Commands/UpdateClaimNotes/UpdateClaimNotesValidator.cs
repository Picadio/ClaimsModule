using ClaimsModule.Application.Claims.Validation;
using FluentValidation;

namespace ClaimsModule.Application.Claims.Commands.UpdateClaimNotes;

internal sealed class UpdateClaimNotesValidator : AbstractValidator<UpdateClaimNotesCommand>
{
    public UpdateClaimNotesValidator()
    {
        RuleFor(command => command.Request.Notes).MaximumLength(4000);
        RuleFor(command => command.IdempotencyKey).OptionalKey();
    }
}
