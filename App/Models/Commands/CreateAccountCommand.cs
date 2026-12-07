namespace App.Models.Commands
{
    public record CreateAccountCommand(string Login, string Email, string Password);
}