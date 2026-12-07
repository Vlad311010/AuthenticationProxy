namespace App.Interfaces
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool VerifyPassword(string providedPassword, string hashedPassword);
    }
}
