namespace GetBetter.Models.Domain;

public class ProgressEntry
{
    public int Id { get; set; }

    public int GoalId { get; set; }
    public Goal Goal { get; set; } = null!;

    public decimal Value { get; set; }
    public DateTime RecordedAt { get; set; }
    public string? Note { get; set; }
}
