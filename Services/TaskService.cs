using Microsoft.EntityFrameworkCore;
using Hangfire;
using ApiNet.Data;
using ApiNet.DTOs;
using ApiNet.Models;
using TaskStatus = ApiNet.Models.TaskStatus;

namespace ApiNet.Services;

public interface ITaskService
{
    Task<TaskResponse> CreateTaskAsync(Guid userId);
    Task<TaskResponse?> GetTaskAsync(Guid taskId, Guid userId);
    Task<List<TaskResponse>> GetTasksAsync(Guid userId);
    Task<TaskResponse> ExecuteTaskAsync(Guid taskId, Guid userId);
    Task CompleteTaskAsync(Guid taskId);
}

public class TaskService(AppDbContext db) : ITaskService
{
    private static readonly Random Rng = new();

    public async Task<TaskResponse> CreateTaskAsync(Guid userId)
    {
        var task = new UserTask { Id = Guid.NewGuid(), UserId = userId, CreatedAt = DateTime.UtcNow };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        return ToResponse(task);
    }

    public async Task<TaskResponse?> GetTaskAsync(Guid taskId, Guid userId)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);
        return task == null ? null : ToResponse(task);
    }

    public async Task<List<TaskResponse>> GetTasksAsync(Guid userId) =>
        await db.Tasks.Where(t => t.UserId == userId).OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskResponse(t.Id, t.Status.ToString(), t.Cost, t.Duration, t.CreatedAt, t.ExecutedAt, t.FailureReason))
            .ToListAsync();

    public async Task<TaskResponse> ExecuteTaskAsync(Guid taskId, Guid userId)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId)
            ?? throw new InvalidOperationException("Task not found");

        if (task.Status is TaskStatus.Completed or TaskStatus.Failed or TaskStatus.Rejected or TaskStatus.Running)
        {
            return ToResponse(task);
        }

        task.Cost ??= Rng.Next(1, 151);
        task.Duration ??= Rng.Next(10, 41);

        var user = await db.Users.FindAsync(userId);
        if (user == null || (user.Credits - task.Cost.Value) < 0)
        {
            task.Status = TaskStatus.Rejected;
            task.FailureReason = "Insufficient credits";
            task.ExecutedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return ToResponse(task);
        }

        user.Credits -= task.Cost.Value;
        db.CreditTransactions.Add(new CreditTransaction {
            Id = Guid.NewGuid(), UserId = userId, Amount = -task.Cost.Value,
            Type = TransactionType.TaskExecution, TaskId = taskId, CreatedAt = DateTime.UtcNow
        });
        
        task.Status = TaskStatus.Running;
        task.ExecutedAt = DateTime.UtcNow;
        
        await db.SaveChangesAsync();
        await tx.CommitAsync();

        BackgroundJob.Schedule<ITaskService>(
            s => s.CompleteTaskAsync(task.Id), 
            TimeSpan.FromSeconds(task.Duration ?? 10));

        return ToResponse(task);
    }

    public async Task CompleteTaskAsync(Guid taskId)
    {
        var task = await db.Tasks.FindAsync(taskId);
        if (task != null && task.Status == TaskStatus.Running)
        {
            task.Status = TaskStatus.Completed;
            await db.SaveChangesAsync();
        }
    }

    private static TaskResponse ToResponse(UserTask t) =>
        new(t.Id, t.Status.ToString(), t.Cost, t.Duration, t.CreatedAt, t.ExecutedAt, t.FailureReason);
}
