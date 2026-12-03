using Core.Enums;

namespace Core.Entities;

public partial class Account
{
    public int Id { get; set; }

    public string PasswordHash { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public string Login { get; set; } = null!;

    public string Email { get; set; } = null!;

    public AccountStatus Status { get; set; }

    public int RoleId { get; set; }

    public virtual Profile? Profile { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual ICollection<Session> Sessions { get; set; } = new List<Session>();
}
