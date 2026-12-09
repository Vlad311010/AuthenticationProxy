namespace App.Models.Dtos
{
    public record AuthenticationResultDto(AccessTokenDto AccessToken, NewRefreshTokenDto RefreshToken);
}
