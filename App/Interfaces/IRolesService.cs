using App.Models.Queries;
using Core.Entities;

namespace App.Interfaces
{
    public interface IRolesService
    {
        Task<Role> GetByName(GetRoleByNameQuery query);
    }
}