namespace GetBetter.Models.Domain;

public class DebtAccount
{
    public int Id { get; set; }

    public int GoalId { get; set; }
    public Goal Goal { get; set; } = null!;

    public string BankName { get; set; } = null!;
    public decimal Amount { get; set; }

    // Annual percentage rate, if known - lets you see which debt to
    // prioritize paying off first (highest interest first).
    public decimal? InterestRate { get; set; }

    public DateTime CreatedAt { get; set; }
}
