using App.Helpers;
using App.Interfaces;
using App.Services;
using Microsoft.Extensions.DependencyInjection;

namespace App.DependencyInjection
{
    public static class DependencyInjectionExtensions
    {
        public static void InjectApp(this IServiceCollection services)
        {
            services.AddTransient<IUsersService, UsersService>();
            services.AddTransient<IPasswordHasher, PasswordHasher>();
            services.AddTransient<IAuthenticationService, AuthenticationService>();
            services.AddTransient<IRolesService, RolesService>();

            services.AddSingleton<IAccessTokenProvider, JwtProvider>();
            services.AddSingleton<IInternalTokenProvider, InternalJwtProvider>();
        }
    }
}
