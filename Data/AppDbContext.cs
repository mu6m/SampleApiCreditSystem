using Microsoft.EntityFrameworkCore;
using ApiNet.Models;

namespace ApiNet.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<UserTask> Tasks => Set<UserTask>();
    public DbSet<CreditTransaction> CreditTransactions => Set<CreditTransaction>();

    protected override void OnModelCreating(ModelBuilder m)
    {
        m.Entity<User>(e => {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Email).IsUnique();
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Credits).HasDefaultValue(500);
        });
        m.Entity<UserTask>(e => {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.Tasks).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.Property(x => x.Status).IsConcurrencyToken();
        });
        m.Entity<CreditTransaction>(e => {
            e.HasKey(x => x.Id);
            e.HasOne(x => x.User).WithMany(u => u.Transactions).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
