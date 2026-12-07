using App.Extensions;
using App.Interfaces;
using App.Models.Queries;
using App.Validators;
using Core.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace App.Services
{
    public class AuthenticationService(IUsersDbContext context, IPasswordHasher passwordService) : IAuthenticationService
    {

        public async Task<bool> Authenticate(AuthenticationQuery query)
        {
            ArgumentNullException.ThrowIfNull(query);

            await new AuthenticationQueryValidator().ValidateAndThrowAsync(query);

            Account? account = await context.Accounts.Where(x => x.Login == query.Identifier || x.Email == query.Identifier.LowerNormalized()).SingleOrDefaultAsync();

            if (account == null || !passwordService.VerifyPassword(query.Password, account.PasswordHash))
            {
                throw new Exception(); // TODO: invalid credentials
            }

            return true;
        }



    }
}
