using App.Configs;
using App.Models.Dtos;

namespace App.Interfaces
{
    public interface IInternalTokenProvider
    {
        AccessTokenDto GenerateAccessToken(TokenClaimsDto claimsDto, JwtParameters jwtParameters);
    }
}
