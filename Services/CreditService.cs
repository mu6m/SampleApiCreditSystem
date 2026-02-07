using Microsoft.EntityFrameworkCore;
using ApiNet.Data;
using ApiNet.DTOs;
using ApiNet.Models;

namespace ApiNet.Services;

public interface ICreditService
{
    Task<int> GetBalanceAsync(Guid userId);
    Task<List<TransactionResponse>> GetTransactionsAsync(Guid userId);
}

public class CreditService(AppDbContext db) : ICreditService
{
    public async Task<int> GetBalanceAsync(Guid userId) =>
        (await db.Users.FindAsync(userId))?.Credits ?? 0;

    public async Task<List<TransactionResponse>> GetTransactionsAsync(Guid userId) =>
        await db.CreditTransactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TransactionResponse(t.Id, t.Amount, t.Type.ToString(), t.TaskId, t.CreatedAt))
            .ToListAsync();
}
