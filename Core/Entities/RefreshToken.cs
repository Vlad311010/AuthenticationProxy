namespace Core.Entities;

public partial class RefreshToken
{
    public int Id { get; set; }

    public string Hash { get; set; } = null!;

    public DateTimeOffset? RevokedAt { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public int? ReplacedByTokenId { get; set; }

    public int SessionId { get; set; }

    public virtual RefreshToken? ReplacedByToken { get; set; }

    public virtual Session Session { get; set; } = null!;
}
