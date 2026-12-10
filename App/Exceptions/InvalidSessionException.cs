namespace App.Exceptions
{
    public class InvalidSessionException : AppException
    {
        public int SessionId { get; }

        public InvalidSessionException(int sessionId) : base($"Session id:{sessionId} is invalid")
        {
            SessionId = sessionId;
        }
    }
}
