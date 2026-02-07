using Hangfire;
using Microsoft.EntityFrameworkCore;
using ApiNet.Data;

namespace ApiNet.Jobs;

public class DataMigrationJob(AppDbContext db, ILogger<DataMigrationJob> log)
{
    public async Task ScheduleExistingUsersAsync()
    {
        var users = await db.Users.ToListAsync();
        log.LogInformation("Migrating {Count} users to new schedule...", users.Count);

        foreach (var user in users)
        {
            var nextGrant = user.LastCreditGrant.AddDays(3);
            var delay = nextGrant - DateTime.UtcNow;
            
            if (delay < TimeSpan.Zero) delay = TimeSpan.Zero;

            BackgroundJob.Schedule<CreditGrantJob>(j => j.GrantCreditsAsync(user.Id), delay);
            log.LogInformation("Scheduled grant for {UserId} in {Delay}", user.Id, delay);
        }
    }
}
