using Api.Contants;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BaseController : Controller
    {
        protected bool TryGetRefreshTokenCookie([NotNullWhen(true)] out string? refreshToken)
        {
            return Request.Cookies.TryGetValue(HttpConstants.RefreshTokenCookie, out refreshToken) && !string.IsNullOrEmpty(refreshToken);
        }
    }
}
