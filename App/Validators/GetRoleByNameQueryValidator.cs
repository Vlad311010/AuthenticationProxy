using App.Models.Queries;
using FluentValidation;

namespace App.Validators
{
    internal class GetRoleByNameQueryValidator : AbstractValidator<GetRoleByNameQuery>
    {
        public GetRoleByNameQueryValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }
}
