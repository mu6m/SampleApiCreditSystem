using Hangfire;
using Microsoft.EntityFrameworkCore;
using ApiNet.Data;
using ApiNet.Models;

namespace ApiNet.Jobs;

public class CreditGrantJob(AppDbContext db, ILogger<CreditGrantJob> log)
{
    public async Task GrantCreditsAsync(Guid userId)
    {
        try
        {
            var user = await db.Users.FindAsync(userId);
            if (user == null) return;

            user.Credits += 100;
            user.LastCreditGrant = DateTime.UtcNow;
            
            db.CreditTransactions.Add(new CreditTransaction {
                Id = Guid.NewGuid(), UserId = user.Id, Amount = 100,
                Type = TransactionType.AutoGrant, CreatedAt = DateTime.UtcNow
            });
            
            await db.SaveChangesAsync();
            log.LogInformation("Granted 100 credits to {UserId}", user.Id);

            BackgroundJob.Schedule<CreditGrantJob>(j => j.GrantCreditsAsync(userId), TimeSpan.FromDays(3));
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Credit grant job error for {UserId}", userId);
            throw; 
        }
    }
}
