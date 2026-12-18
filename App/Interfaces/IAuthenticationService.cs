using App.Models.Commands;
using App.Models.Dtos;
using App.Models.Queries;

namespace App.Interfaces
{
    public interface IAuthenticationService
    {
        Task<AuthenticationResultDto> AuthenticateAsync(AuthenticationQuery query);
        Task LogoutAsync(RefreshTokenCommand command);
        Task<AuthenticationResultDto> RefreshSessionAsync(RefreshTokenCommand command);
    }
}