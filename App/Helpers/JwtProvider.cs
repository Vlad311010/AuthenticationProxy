using App.Configs;
using App.Interfaces;
using App.Models.Dtos;
using Core;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace App.Helpers
{
    internal class JwtProvider(TimeProvider timeProvider) : IJwtProvider
    {
        TimeSpan tokenLifeTime = new TimeSpan(0, 15, 0);
        public AccessTokenDto GenerateAccessToken(TokenClaimsDto claimsDto, JwtParameters jwtParameters)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, claimsDto.AccountId.ToString()),
                new Claim(ClaimTypes.Name, claimsDto.Login),
                new Claim(ClaimTypes.Role, claimsDto.Role),
                new Claim(AdditionalClaimTypes.SessionId, claimsDto.SessionId.ToString()),
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtParameters.SecretKey)
            );

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256
            );

            DateTimeOffset expiresAt = timeProvider.GetUtcNow().Add(tokenLifeTime);
            var token = new JwtSecurityToken(
                issuer: jwtParameters.Issuer,
                audience: jwtParameters.Audience,
                claims: claims,
                expires: expiresAt.UtcDateTime,
                signingCredentials: credentials
            );

            return new AccessTokenDto(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}
