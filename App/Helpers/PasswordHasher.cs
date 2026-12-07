using App.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace App.Helpers
{
    internal class PasswordHasher : IPasswordHasher
    {
        readonly PasswordHasher<string> hasher = new PasswordHasher<string>();

        public string Hash(string password)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(password);

            return hasher.HashPassword(null!, password);
        }

        public bool VerifyPassword(string providedPassword, string hashedPassword)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(providedPassword);
            ArgumentException.ThrowIfNullOrWhiteSpace(hashedPassword);

            var result = hasher.VerifyHashedPassword(
                null!,
                hashedPassword,
                providedPassword);

            return result != PasswordVerificationResult.Failed;
        }
    }
}
