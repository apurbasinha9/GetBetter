namespace GetBetter.Models.Domain;

public class Reminder
{
    public int Id { get; set; }

    public int GoalId { get; set; }
    public Goal Goal { get; set; } = null!;

    public ReminderFrequency Frequency { get; set; }
    public TimeOnly TimeOfDay { get; set; }

    // Only set when Frequency is OneTime.
    public DateOnly? DueDate { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime? LastTriggeredAt { get; set; }
}
