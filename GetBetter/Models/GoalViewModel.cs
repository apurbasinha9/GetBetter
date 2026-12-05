using System.ComponentModel.DataAnnotations;
using GetBetter.Models.Domain;

namespace GetBetter.Models;

public class GoalViewModel
{
    public int Id { get; set; }

    [Required]
    public GoalCategory Category { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = null!;

    [Required, StringLength(20)]
    public string Unit { get; set; } = null!;

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Target must be greater than 0.")]
    public decimal TargetValue { get; set; }

    [Range(0, double.MaxValue)]
    public decimal CurrentValue { get; set; }

    [Display(Name = "Start date")]
    public DateOnly? StartDate { get; set; }

    [Display(Name = "Target date")]
    public DateOnly? TargetDate { get; set; }
}
