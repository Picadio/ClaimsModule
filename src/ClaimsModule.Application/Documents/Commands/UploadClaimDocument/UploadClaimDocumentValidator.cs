using ClaimsModule.Application.Claims.Validation;
using FluentValidation;

namespace ClaimsModule.Application.Documents.Commands.UploadClaimDocument;

internal sealed class UploadClaimDocumentValidator : AbstractValidator<UploadClaimDocumentCommand>
{
    public UploadClaimDocumentValidator()
    {
        RuleFor(command => command.FileName).NotEmpty().MaximumLength(512);
        RuleFor(command => command.DocumentType).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Notes).MaximumLength(2000);
        RuleFor(command => command.IdempotencyKey).OptionalKey();
    }
}
