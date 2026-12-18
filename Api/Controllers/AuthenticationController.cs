using Api.Contants;
using Api.Models.RequestModels;
using Api.Models.ResponseModels;
using App.Interfaces;
using App.Models.Commands;
using App.Models.Dtos;
using App.Models.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public class AuthenticationController(IAuthenticationService authenticationService, TimeProvider timeProvider) : BaseController
    {
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType<AuthententicationResponseModel>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestModel requestModel)
        {
            AuthenticationQuery query = new(requestModel.Identifier, requestModel.Password);
            AuthenticationResultDto tokens = await authenticationService.AuthenticateAsync(query);

            WriteRefreshTokenCookies(tokens.RefreshToken);

            return Ok(new AuthententicationResponseModel(
                tokens.AccessToken.Token,
                (long)(tokens.AccessToken.ExpiresAt - timeProvider.GetUtcNow()).TotalSeconds,
                tokens.AccessToken.ExpiresAt
            ));
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        [ProducesResponseType<AuthententicationResponseModel>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh()
        {
            if (!TryGetRefreshTokenCookie(out string? refreshToken))
            {
                return Unauthorized();
            }

            RefreshTokenCommand command = new(refreshToken);
            AuthenticationResultDto tokens = await authenticationService.RefreshSessionAsync(command);

            WriteRefreshTokenCookies(tokens.RefreshToken);

            return Ok(new AuthententicationResponseModel(
                tokens.AccessToken.Token,
                (long)(tokens.AccessToken.ExpiresAt - timeProvider.GetUtcNow()).TotalSeconds,
                tokens.AccessToken.ExpiresAt
            ));
        }

        [HttpPost("logout")]
        [ProducesResponseType<AuthententicationResponseModel>(StatusCodes.Status204NoContent)]
        public IActionResult Logout()
        {
            if (!TryGetRefreshTokenCookie(out string? refreshToken))
            {
                return Unauthorized();
            }

            RefreshTokenCommand command = new(refreshToken);
            authenticationService.LogoutAsync(command);

            Response.Cookies.Delete(HttpConstants.RefreshTokenCookie, new CookieOptions
            {
                Path = HttpConstants.RefreshTokenCookiePath
            });

            return NoContent();
        }

        private void WriteRefreshTokenCookies(RefreshTokenDto refreshToken)
        {
            Response.Cookies.Append(HttpConstants.RefreshTokenCookie, refreshToken.RawRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = refreshToken.ExpiresAt,
                Path = HttpConstants.RefreshTokenCookiePath
            });

        }
    }
}
