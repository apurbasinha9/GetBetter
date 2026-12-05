using System.ComponentModel.DataAnnotations;
using GetBetter.Models.Domain;

namespace GetBetter.Models;

public class ReminderViewModel
{
    [Required]
    public int GoalId { get; set; }

    [Required]
    public ReminderFrequency Frequency { get; set; }

    [Required]
    public TimeOnly TimeOfDay { get; set; }

    // Required when Frequency is OneTime.
    public DateOnly? DueDate { get; set; }
}
