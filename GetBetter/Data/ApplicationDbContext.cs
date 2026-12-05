using GetBetter.Models;
using GetBetter.Models.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GetBetter.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<ProgressEntry> ProgressEntries => Set<ProgressEntry>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<DebtAccount> DebtAccounts => Set<DebtAccount>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Goal>(entity =>
        {
            entity.Property(g => g.TargetValue).HasPrecision(18, 2);
            entity.Property(g => g.CurrentValue).HasPrecision(18, 2);

            entity.HasOne(g => g.User)
                .WithMany(u => u.Goals)
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ProgressEntry>(entity =>
        {
            entity.Property(p => p.Value).HasPrecision(18, 2);

            entity.HasOne(p => p.Goal)
                .WithMany(g => g.ProgressEntries)
                .HasForeignKey(p => p.GoalId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Reminder>(entity =>
        {
            entity.HasOne(r => r.Goal)
                .WithMany(g => g.Reminders)
                .HasForeignKey(r => r.GoalId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<DebtAccount>(entity =>
        {
            entity.Property(d => d.Amount).HasPrecision(18, 2);
            entity.Property(d => d.InterestRate).HasPrecision(5, 2);

            entity.HasOne(d => d.Goal)
                .WithMany(g => g.DebtAccounts)
                .HasForeignKey(d => d.GoalId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
