namespace ApiNet.Models;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int Credits { get; set; } = 500;
    public DateTime RegisteredAt { get; set; }
    public DateTime LastCreditGrant { get; set; }
    public ICollection<UserTask> Tasks { get; set; } = new List<UserTask>();
    public ICollection<CreditTransaction> Transactions { get; set; } = new List<CreditTransaction>();
}
