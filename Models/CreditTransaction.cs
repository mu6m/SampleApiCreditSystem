namespace ApiNet.Models;

public enum TransactionType { Initial, AutoGrant, TaskExecution, Refund }

public class CreditTransaction
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int Amount { get; set; }
    public TransactionType Type { get; set; }
    public Guid? TaskId { get; set; }
    public DateTime CreatedAt { get; set; }
    public User User { get; set; } = null!;
}
