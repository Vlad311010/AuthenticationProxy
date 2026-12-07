using App.Exceptions;
using App.Extensions;
using App.Interfaces;
using App.Models.Commands;
using App.Validators;
using Core.Entities;
using Core.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace App.Services
{
    public class UsersService(IUsersDbContext context, IPasswordHasher passwordHasher, IRolesService rolesService, TimeProvider timeProvider) : IUsersService
    {
        public async Task CreateUserAsync(CreateAccountCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);

            await new CreateAccountCommandValidator().ValidateAndThrowAsync(command);

            Account? acountWithSameLogin = await context.Accounts.Where(x => x.Login == command.Login).SingleOrDefaultAsync();
            Account? acountWithSameEmail = await context.Accounts.Where(x => x.Email == command.Email).SingleOrDefaultAsync();
            if (acountWithSameLogin != null)
            {
                throw new DuplicateAccountLoginException(command.Login);
            }
            else if (acountWithSameEmail != null)
            {
                throw new DuplicateAccountEmailException(command.Email);
            }

            string hashedPassword = passwordHasher.Hash(command.Password);
            DateTimeOffset timestamp = timeProvider.GetUtcNow();

            int userRoleId = (await rolesService.GetByName(new("user"))).Id;
            Account account = new Account()
            {
                PasswordHash = hashedPassword,
                CreatedAt = timestamp,
                UpdatedAt = timestamp,
                Login = command.Login,
                Email = command.Email.LowerNormalized(),
                Status = AccountStatus.Active,
                RoleId = userRoleId
            };

            await context.Accounts.AddAsync(account);

            Profile profile = new Profile()
            {
                Account = account
            };

            await context.Profiles.AddAsync(profile);

            await context.SaveChangesAsync();
        }
    }
}
