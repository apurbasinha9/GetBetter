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

    public DateTime CreatedAt { get; set; }

    public ICollection<ProgressEntry> ProgressEntries { get; set; } = new List<ProgressEntry>();
    public ICollection<Reminder> Reminders { get; set; } = new List<Reminder>();
}
