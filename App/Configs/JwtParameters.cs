namespace App.Configs
{
    public class JwtParameters()
    {
        public const string JwtSectionName = "Jwt";
        public const string InternalJwtSectionName = "InternalJwt";

        public required string Issuer { get; set; }
        public required string Audience { get; set; }
        public required string SecretKey { get; set; }
        public TimeSpan Lifetime { get; set; } = new TimeSpan(0, 1, 0);
    }
}
