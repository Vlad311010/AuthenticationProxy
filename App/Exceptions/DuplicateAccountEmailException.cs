namespace App.Exceptions
{
    public class DuplicateAccountEmailException : AppException
    {
        public string Email { get; private init; }

        public DuplicateAccountEmailException(string email) : this(email, "Account with the same email already exists") { }

        public DuplicateAccountEmailException(string email, string message) : base(message)
        {
            Email = email;
        }
    }
}
