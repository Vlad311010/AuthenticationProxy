namespace App.Models.Dtos
{
    public record RefreshTokenDto(string RawRefreshToken, DateTimeOffset ExpiresAt);
}
