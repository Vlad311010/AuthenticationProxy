using Api.Models.RequestModels;
using Api.Models.ResponseModels;
using App.Interfaces;
using App.Models.Dtos;
using App.Models.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    public class AuthenticationController(IAuthenticationService authenticationService, TimeProvider timeProvider) : BaseController
    {
        [HttpPost("login")]
        [ProducesResponseType<AuthententicationResponseModel>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] LoginRequestModel requestModel)
        {
            AuthenticationQuery query = new(requestModel.Identifier, requestModel.Password);
            AuthenticationResultDto response = await authenticationService.AuthenticateAsync(query);

            Response.Cookies.Append("refreshToken", response.RefreshToken.RawRefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = response.RefreshToken.ExpiresAt,
                Path = "/auth"
            });

            return Ok(new AuthententicationResponseModel(
                    response.AccessToken.Token,
                    (long)(response.AccessToken.ExpiresAt - timeProvider.GetUtcNow()).TotalSeconds,
                    response.AccessToken.ExpiresAt
                )
            );
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok("Log Out");
        }
    }
}
