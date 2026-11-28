using ClaimsModule.Application.Claims.Validation;
using FluentValidation;

namespace ClaimsModule.Application.Claims.Commands.LinkClaimPolicy;

internal sealed class LinkClaimPolicyValidator : AbstractValidator<LinkClaimPolicyCommand>
{
    public LinkClaimPolicyValidator()
    {
        RuleFor(command => command.Request.PolicyId).NotEmpty();
        RuleFor(command => command.IdempotencyKey).OptionalKey();
    }
}
