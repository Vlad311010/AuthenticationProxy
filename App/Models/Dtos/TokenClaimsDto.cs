namespace App.Models.Dtos
{
    public record TokenClaimsDto(int AccountId, string Login, string Role, int SessionId);
}
