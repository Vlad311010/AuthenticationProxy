using App.Configs;
using App.Exceptions;
using App.Extensions;
using App.Helpers;
using App.Interfaces;
using App.Models.Commands;
using App.Models.Dtos;
using App.Models.Queries;
using App.Validators;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace App.Services
{
    public class AuthenticationService(
        IUsersDbContext context,
        IPasswordHasher passwordService,
        IAccessTokenProvider jwtProvider,
        TimeProvider timeProvider,
        IHttpContextAccessor httpContextAccessor,
        IOptionsMonitor<JwtParameters> jwtOptions,
        IOptions<SessionParameters> sessionOptions) : IAuthenticationService
    {
        private readonly JwtParameters jwtOptions = jwtOptions.Get(JwtParameters.JwtSectionName);
        private readonly SessionParameters sessionOptions = sessionOptions.Value;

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

            (Session session, RefreshTokenDto refreshTokenDto) = await CreateSessionAsync(account.Id);
            await context.SaveChangesAsync();

            TokenClaimsDto claims = new(account.Id, account.Login, account.Role.Name, session.Id);
            AccessTokenDto accessTokenDto = jwtProvider.GenerateAccessToken(claims, jwtOptions);

            return new AuthenticationResultDto(accessTokenDto, refreshTokenDto);
        }

        public async Task<AuthenticationResultDto> RefreshSessionAsync(RefreshTokenCommand command)
        {
            string tokenHash = RefreshTokenProvider.HashRefreshToken(command.refreshToken);
            RefreshToken? token = await context.RefreshTokens
                .Include(x => x.Session)
                .ThenInclude(x => x.Account)
                .ThenInclude(x => x.Role)
                .Where(x => x.Hash == tokenHash).SingleOrDefaultAsync();


            DateTimeOffset timeStamp = timeProvider.GetUtcNow();
            if (token is null || token.RevokedAt.HasValue || token.ExpiresAt <= timeStamp)
            {
                throw new InvalidRefreshTokenException(tokenHash);
            }
            else if (token.Session.RevokedAt.HasValue || token.Session.ExpiresAt <= timeStamp)
            {
                token.RevokedAt ??= timeStamp;
                await context.SaveChangesAsync();

                throw new InvalidSessionException(token.SessionId);
            }

            Account account = token.Session.Account;
            TokenClaimsDto claims = new(account.Id, account.Login, account.Role.Name, token.Session.Id);
            AccessTokenDto accessTokenDto = jwtProvider.GenerateAccessToken(claims, jwtOptions);

            RefreshTokenDto refreshTokenDto = await RotateTokenAsync(token, token.Session);
            await context.SaveChangesAsync();

            return new AuthenticationResultDto(accessTokenDto, refreshTokenDto);
        }

        public async Task LogoutAsync(RefreshTokenCommand command)
        {
            string tokenHash = RefreshTokenProvider.HashRefreshToken(command.refreshToken);
            RefreshToken? token = await context.RefreshTokens
                .Include(x => x.Session)
                .ThenInclude(x => x.Account)
                .ThenInclude(x => x.Role)
                .Where(x => x.Hash == tokenHash).SingleOrDefaultAsync();

            DateTimeOffset timeStamp = timeProvider.GetUtcNow();
            if (token is null || token.RevokedAt.HasValue || token.ExpiresAt <= timeStamp)
            {
                return;
            }
            else if (token.Session.RevokedAt.HasValue || token.Session.ExpiresAt <= timeStamp)
            {
                token.RevokedAt ??= timeStamp;
                await context.SaveChangesAsync();

                return;
            }

            token.RevokedAt = timeStamp;
            token.UpdatedAt = timeStamp;

            token.Session.RevokedAt = timeStamp;
            token.Session.UpdatedAt = timeStamp;

            await context.SaveChangesAsync();
        }

        private async Task<(Session, RefreshTokenDto)> CreateSessionAsync(int accountId)
        {
            DateTimeOffset timestamp = timeProvider.GetUtcNow();
            Session session = new Session()
            {
                AccountId = accountId,
                CreatedAt = timestamp,
                LastUsedAt = timestamp,
                UpdatedAt = timestamp,
                ExpiresAt = timestamp.Add(sessionOptions.SessionLifetime),
                RevokedAt = null,

                UserAgent = UserAgent,
                IpAddress = IpAddress
            };

            await context.Sessions.AddAsync(session);

            string refreshTokenString = RefreshTokenProvider.GenerateRefreshToken();
            RefreshToken refreshToken = new RefreshToken()
            {
                Hash = RefreshTokenProvider.HashRefreshToken(refreshTokenString),
                Session = session,
                CreatedAt = timestamp,
                UpdatedAt = timestamp,
                ExpiresAt = timestamp.Add(sessionOptions.RefreshTokenLifetime),
                RevokedAt = null,
                ReplacedByTokenId = null,
            };

            await context.RefreshTokens.AddAsync(refreshToken);

            return (session, new(refreshTokenString, refreshToken.ExpiresAt));
        }

        private async Task<RefreshTokenDto> RotateTokenAsync(RefreshToken refreshToken, Session session)
        {
            DateTimeOffset timestamp = timeProvider.GetUtcNow();

            string refreshTokenString = RefreshTokenProvider.GenerateRefreshToken();
            RefreshToken newRefreshToken = new RefreshToken()
            {
                Hash = RefreshTokenProvider.HashRefreshToken(refreshTokenString),
                Session = session,
                CreatedAt = timestamp,
                UpdatedAt = timestamp,
                ExpiresAt = timestamp.Add(sessionOptions.RefreshTokenLifetime),
                RevokedAt = null,
                ReplacedByTokenId = null,
            };

            refreshToken.RevokedAt = timestamp;
            refreshToken.UpdatedAt = timestamp;
            refreshToken.ReplacedByToken = newRefreshToken;

            session.LastUsedAt = timestamp;
            session.UpdatedAt = timestamp;

            return new(refreshTokenString, refreshToken.ExpiresAt);
        }

        private string? UserAgent => httpContextAccessor.HttpContext?.Request.Headers["UserAgent"];

        private string? IpAddress => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
    }
}
