using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace App.Interfaces
{
    public interface IUsersDbContext
    {
        DbSet<Account> Accounts { get; set; }
        DbSet<Profile> Profiles { get; set; }
        DbSet<RefreshToken> RefreshTokens { get; set; }
        DbSet<Role> Roles { get; set; }
        DbSet<Session> Sessions { get; set; }

        Task SaveChangesAsync();
    }
}