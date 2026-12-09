using App.Configs;
using App.Extensions;
using App.Helpers;
using App.Interfaces;
using App.Models.Dtos;
using App.Models.Queries;
using App.Validators;
using Core.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace App.Services
{
    public class AuthenticationService(
        IUsersDbContext context,
        IPasswordHasher passwordService,
        IJwtProvider jwtProvider,
        TimeProvider timeProvider,
        IOptions<JwtParameters> jwtOptions) : IAuthenticationService
    {
        TimeSpan defaultSessionLifeTime = new TimeSpan(30, 0, 0, 0);
        TimeSpan refreshTokenLifeTime = new TimeSpan(7, 0, 0, 0);

        public async Task<AuthenticationResultDto> AuthenticateAsync(AuthenticationQuery query)
        {
            ArgumentNullException.ThrowIfNull(query);

            await new AuthenticationQueryValidator().ValidateAndThrowAsync(query);

            Account? account = await context.Accounts
                .Include(x => x.Role)
                .Where(x => x.Login == query.Identifier || x.Email == query.Identifier.LowerNormalized())
                .SingleOrDefaultAsync();

            if (account == null || !passwordService.VerifyPassword(query.Password, account.PasswordHash))
            {
                throw new Exception(); // TODO: invalid credentials
            }

            (Session session, NewRefreshTokenDto refreshTokenDto) = await CreateSessionAsync(account.Id);
            await context.SaveChangesAsync();

            TokenClaimsDto claims = new(account.Id, account.Login, account.Role.Name, session.Id);
            AccessTokenDto accessTokenDto = jwtProvider.GenerateAccessToken(claims, jwtOptions.Value);
            return new AuthenticationResultDto(accessTokenDto, refreshTokenDto);


            /*
            // session handling logic
            /// check existing refrest token 
            /// 1. valid
            /// - check session
            /// - 1. valid
            /// - - refresh session + update it
            /// - 2 invalid
            /// - - invalidate related refresh tokens, create new session. GOTO (A) token creation 
            /// 2. invalid
            /// - (A) create new refresh token, swap with old, update session data (attach token)
            */
        }

        private async Task<(Session, NewRefreshTokenDto)> CreateSessionAsync(int accountId)
        {
            DateTimeOffset timestamp = timeProvider.GetUtcNow();
            Session session = new Session()
            {
                AccountId = accountId,
                CreatedAt = timestamp,
                LastUsedAt = timestamp,
                UpdatedAt = timestamp,
                ExpiresAt = timestamp.Add(defaultSessionLifeTime),
                RevokedAt = null,

                DeviceName = null,
                UserAgent = null,
                IpAddress = null
            };

            await context.Sessions.AddAsync(session);

            string refreshTokenString = RefreshTokenGenerator.GenerateRefreshToken();
            RefreshToken refreshToken = new RefreshToken()
            {
                Hash = RefreshTokenGenerator.HashRefreshToken(refreshTokenString),
                Session = session,
                CreatedAt = timestamp,
                UpdatedAt = timestamp,
                ExpiresAt = timestamp.Add(refreshTokenLifeTime),
                RevokedAt = null,
                ReplacedByTokenId = null,
            };

            await context.RefreshTokens.AddAsync(refreshToken);

            return (session, new(refreshTokenString, refreshToken.ExpiresAt));
        }
    }
}
