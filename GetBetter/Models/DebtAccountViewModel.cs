using System.ComponentModel.DataAnnotations;

namespace GetBetter.Models;

public class DebtAccountViewModel
{
    public int Id { get; set; }
    public int GoalId { get; set; }

    [Required]
    public string BankName { get; set; } = null!;

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }

    [Range(0, 100)]
    public decimal? InterestRate { get; set; }
}
