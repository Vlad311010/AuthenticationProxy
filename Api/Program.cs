using Api.Configs;
using Api.Extensions;
using Api.Helpers;
using Api.Middlewares;
using App.DependencyInjection;
using Infrastructure.DbContexts;
using Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("AuthenticationProxy"))
    .AddTransforms<InternalTokenTransformProvider>();

var allowedOrigins = builder.Configuration
    .GetSection(CorsParameters.SectionName)
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowCredentials()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


builder.Services.AddDbContext<UsersContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Users"))
);

builder.RegisterOptions();

builder.SetupAuthentication();

builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddHttpContextAccessor();

builder.Services.InjectApp();
builder.Services.InjectInfrastructure();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapReverseProxy();

app.Run();
