namespace Core.Entities;

public partial class Session
{
    public int Id { get; set; }

    public int AccountId { get; set; }

    public string? DeviceName { get; set; }

    public string? UserAgent { get; set; }

    public string? IpAddress { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset? RevokedAt { get; set; }

    public DateTimeOffset LastUsedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
