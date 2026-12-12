using App.Configs;
using App.Interfaces;
using App.Models.Dtos;
using Core;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;

namespace App.Helpers
{
    internal class InternalJwtProvider(TimeProvider timeProvider) : IInternalTokenProvider
    {
        public AccessTokenDto GenerateAccessToken(TokenClaimsDto claimsDto, JwtParameters jwtParameters)
        {
            var rsa = RSA.Create();
            rsa.ImportFromPem(File.ReadAllText("internal-private-key.pem"));
            var signingKey = new RsaSecurityKey(rsa);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, claimsDto.AccountId.ToString()),
                new Claim(ClaimTypes.Name, claimsDto.Login),
                new Claim(ClaimTypes.Role, claimsDto.Role),
                new Claim(AdditionalClaimTypes.SessionId, claimsDto.SessionId.ToString()),
            };

            var credentials = new SigningCredentials(
                signingKey,
                SecurityAlgorithms.RsaSha256
            );

            DateTimeOffset timestamp = timeProvider.GetUtcNow();
            DateTimeOffset expiresAt = timestamp.Add(jwtParameters.Lifetime).DateTime;

            var token = new JwtSecurityToken(
                issuer: jwtParameters.Issuer,
                audience: jwtParameters.Audience,
                claims: claims,
                expires: expiresAt.DateTime,
                notBefore: timestamp.DateTime,
                signingCredentials: credentials
            );

            return new AccessTokenDto(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }
    }
}
