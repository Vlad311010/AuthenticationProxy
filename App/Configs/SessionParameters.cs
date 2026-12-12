namespace App.Configs
{
    public class SessionParameters
    {
        public const string SectionName = "Session";

        public TimeSpan SessionLifetime { get; set; } = new TimeSpan(1, 0, 0, 0);
        public TimeSpan RefreshTokenLifetime { get; set; } = new TimeSpan(0, 0, 1, 0);
    }
}
