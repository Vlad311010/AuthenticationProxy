using App.Interfaces;
using Infrastructure.DbContexts;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection
{
    public static class DependencyInjectionExtensions
    {
        public static void InjectInfrastructure(this IServiceCollection services)
        {
            services.AddTransient<IUsersDbContext, UsersContext>();
        }
    }
}
