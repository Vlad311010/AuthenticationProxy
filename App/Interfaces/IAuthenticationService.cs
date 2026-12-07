using App.Models.Queries;

namespace App.Interfaces
{
    public interface IAuthenticationService
    {
        Task<bool> Authenticate(AuthenticationQuery query);
    }
}