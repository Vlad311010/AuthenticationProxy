namespace App.Models.Dtos
{
    public record AuthenticationResultDto(AccessTokenDto AccessToken, RefreshTokenDto RefreshToken);
}
