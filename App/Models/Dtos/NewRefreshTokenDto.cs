namespace App.Models.Dtos
{
    public record NewRefreshTokenDto(string RawRefreshToken, DateTimeOffset ExpiresAt);
}
