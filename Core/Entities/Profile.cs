namespace Core.Entities;

public partial class Profile
{
    public int Id { get; set; }

    public int AccountId { get; set; }

    public virtual Account Account { get; set; } = null!;
}
