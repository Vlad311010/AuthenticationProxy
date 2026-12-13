using App.Configs;
using App.Interfaces;
using App.Models.Dtos;
using Core;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Security.Claims;
using Yarp.ReverseProxy.Transforms;
using Yarp.ReverseProxy.Transforms.Builder;

namespace Api.Helpers
{

    public sealed class InternalTokenTransformProvider(IInternalTokenProvider tokenProvider, IOptionsMonitor<JwtParameters> jwtOptions) : ITransformProvider
    {
        private readonly JwtParameters jwtOptions = jwtOptions.Get(JwtParameters.InternalJwtSectionName);

        public void ValidateRoute(TransformRouteValidationContext context) { }

        public void ValidateCluster(TransformClusterValidationContext context) { }

        public void Apply(TransformBuilderContext context)
        {
            if (context.Route.RouteId != "backend-route")
                return;

            context.AddRequestTransform(transformContext =>
            {
                var user = transformContext.HttpContext.User;

                if (user.Identity?.IsAuthenticated != true)
                    throw new UnauthorizedAccessException(
                        "An authenticated user is required.");

                string login = user.Identity?.Name!;
                string role = user.FindFirstValue(ClaimTypes.Role)!;
                int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out int accountId);
                int.TryParse(user.FindFirstValue(AdditionalClaimTypes.SessionId), out int sessionId);

                TokenClaimsDto claimDto = new(accountId, login, role, sessionId);
                var internalToken = tokenProvider.GenerateAccessToken(claimDto, jwtOptions);

                transformContext.ProxyRequest.Headers.Authorization = new AuthenticationHeaderValue(JwtBearerDefaults.AuthenticationScheme, internalToken.Token);

                return ValueTask.CompletedTask;
            });
        }
    }
}
