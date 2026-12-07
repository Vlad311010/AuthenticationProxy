using App.Models.Commands;

namespace App.Interfaces
{
    public interface IUsersService
    {
        Task CreateUserAsync(CreateAccountCommand command);
    }
}