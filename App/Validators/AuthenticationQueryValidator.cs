using App.Extensions;
using App.Models.Queries;
using FluentValidation;

namespace App.Validators
{
    internal class AuthenticationQueryValidator : AbstractValidator<AuthenticationQuery>
    {
        InlineValidator<string> loginRule = new InlineValidator<string>() { v => v.RuleFor(x => x).Login() };
        InlineValidator<string> emailRule = new InlineValidator<string>() { v => v.RuleFor(x => x).Email() };
        public AuthenticationQueryValidator()
        {
            RuleFor(x => x.Identifier)
                .Must(identifier =>
                    loginRule.Validate(identifier).IsValid || emailRule.Validate(identifier).IsValid
                )
                .WithMessage("Identifier must be a valid email or login.");
        }
    }
}
