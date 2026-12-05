namespace GetBetter.Models.Domain;

public class Goal
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;

    public GoalCategory Category { get; set; }
    public string Name { get; set; } = null!;
    public string Unit { get; set; } = null!;

    public decimal TargetValue { get; set; }
    public decimal CurrentValue { get; set; }

    // For most categories, the date you started working toward this goal.
    // For BadHabit, this is the date the current streak began - it gets
    // reset forward whenever a relapse is logged.
    public DateOnly? StartDate { get; set; }

    // Optional deadline, shown on the goal card - informational only.
    public DateOnly? TargetDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public ICollection<ProgressEntry> ProgressEntries { get; set; } = new List<ProgressEntry>();
    public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
    public ICollection<DebtAccount> DebtAccounts { get; set; } = new List<DebtAccount>();
}
