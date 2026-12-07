using App.Exceptions;
using App.Extensions;
using App.Interfaces;
using App.Models.Queries;
using App.Validators;
using Core.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace App.Services
{
    internal class RolesService(IUsersDbContext context) : IRolesService
    {
        public async Task<Role> GetByName(GetRoleByNameQuery query)
        {
            ArgumentNullException.ThrowIfNull(query);

            await new GetRoleByNameQueryValidator().ValidateAndThrowAsync(query);

            Role? role = await context.Roles.Where(x => x.Name == query.Name.LowerNormalized()).SingleOrDefaultAsync();
            EntityNotFoundException<Role>.ThrowIfNull(role, query.Name);

            return role;
        }
    }
}
