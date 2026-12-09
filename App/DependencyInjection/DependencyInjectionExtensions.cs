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
            services.AddTransient<IJwtProvider, JwtProvider>();
            services.AddTransient<IRolesService, RolesService>();
        }
    }
}
