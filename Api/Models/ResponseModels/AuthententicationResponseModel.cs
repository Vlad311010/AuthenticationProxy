namespace Api.Models.ResponseModels
{
    public record AuthententicationResponseModel(
        string Token,
        long ExpiresIn,
        DateTimeOffset ExpiresAt,
        string TokenType = "Bearer"
    );
}
