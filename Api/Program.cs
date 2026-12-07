using Api.Middlewares;
using App.DependencyInjection;
using Infrastructure.DbContexts;
using Infrastructure.DependencyInjection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("AuthenticationProxy"));

builder.Services.AddDbContext<UsersContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Users"))
);

var jwt = builder.Configuration.GetSection("Jwt");



builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

builder.Services.InjectApp();
builder.Services.InjectInfrastructure();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// app.UseAuthentication();
// app.UseAuthorization();


app.MapControllers();
app.MapReverseProxy();

app.Run();
