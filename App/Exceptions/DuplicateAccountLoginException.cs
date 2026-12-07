namespace App.Exceptions
{
    public class DuplicateAccountLoginException : AppException
    {
        public string Login { get; private init; }

        public DuplicateAccountLoginException(string login) : this(login, "Account with the same login already exists") { }

        public DuplicateAccountLoginException(string login, string message) : base(message)
        {
            Login = login;
        }
    }
}
