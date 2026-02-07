namespace ApiNet.Models;

public enum TaskStatus { Created, Running, Completed, Failed, Rejected }

public class UserTask
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.Created;
    public int? Cost { get; set; }
    public int? Duration { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ExecutedAt { get; set; }
    public string? FailureReason { get; set; }
    public User User { get; set; } = null!;
}
