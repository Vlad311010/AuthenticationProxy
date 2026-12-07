using FluentValidation;

namespace App.Extensions
{
    internal static class ValidatorExtensions
    {
        public static IRuleBuilderOptions<T, string> Login<T>(this IRuleBuilder<T, string> rule)
        {
            const int loginMaxLength = 128;
            const int loginMinLength = 3;

            return rule.NotEmpty()
                .MinimumLength(loginMinLength)
                .MaximumLength(loginMaxLength)
                .Matches(@"^[a-zA-Z0-9._-]+$")
                .WithMessage("Login can contain only letters, numbers, dots, underscores and hyphens.");
        }

        public static IRuleBuilderOptions<T, string> Email<T>(this IRuleBuilder<T, string> rule)
        {
            const int emailMaxLength = 256;

            return rule.NotEmpty()
               .EmailAddress()
               .MaximumLength(emailMaxLength);
        }

        public static IRuleBuilderOptions<T, string> AccountPassword<T>(this IRuleBuilder<T, string> rule)
        {
            const int passwordMaxLength = 256;
            const int passwordMinLength = 2;

            return rule.NotEmpty()
                .MinimumLength(passwordMinLength)
                .MaximumLength(passwordMaxLength);
        }
    }
}
