using App.Configs;
using App.Models.Dtos;

namespace App.Interfaces
{
    public interface IAccessTokenProvider
    {
        AccessTokenDto GenerateAccessToken(TokenClaimsDto claimsDto, JwtParameters jwtParameters);
    }
}
