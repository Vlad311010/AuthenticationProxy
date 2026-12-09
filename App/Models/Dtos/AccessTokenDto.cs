namespace App.Models.Dtos
{
    public record AccessTokenDto(string Token, DateTimeOffset ExpiresAt);
}
