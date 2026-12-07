using Api.Models.RequestModels;
using App.Interfaces;
using App.Models.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    public class AuthenticationController(IAuthenticationService authenticationService) : BaseController
    {
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestModel requestModel)
        {
            AuthenticationQuery query = new AuthenticationQuery(requestModel.Identifier, requestModel.Password);
            await authenticationService.Authenticate(query);

            return Ok("Log In");
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            return Ok("Log Out");
        }
    }
}
