using App.Extensions;
using App.Models.Commands;
using FluentValidation;

namespace App.Validators
{
    internal class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
    {
        public CreateAccountCommandValidator()
        {
            RuleFor(x => x.Login).Login();

            RuleFor(x => x.Email).Email();

            RuleFor(x => x.Password).AccountPassword();
        }
    }
}
