namespace App.Exceptions
{
    public class InvalidRefreshTokenException : AppException
    {
        public string TokenHash { get; }

        public InvalidRefreshTokenException(string tokenHash) : base("Refresh token expired, revoked or not found")
        {
            TokenHash = tokenHash;
        }
    }
}
