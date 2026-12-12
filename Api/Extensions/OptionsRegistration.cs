using App.Configs;

namespace Api.Extensions
{
    public static class OptionsRegistration
    {
        public static void RegisterOptions(this WebApplicationBuilder builder)
        {
            builder.Services
                .AddOptions<JwtParameters>(JwtParameters.JwtSectionName)
                .Bind(builder.Configuration.GetSection(JwtParameters.JwtSectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services
                .AddOptions<JwtParameters>(JwtParameters.InternalJwtSectionName)
                .Bind(builder.Configuration.GetSection(JwtParameters.InternalJwtSectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services
                .AddOptions<SessionParameters>(SessionParameters.SectionName)
                .Bind(builder.Configuration.GetSection(SessionParameters.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();
        }
    }
}
