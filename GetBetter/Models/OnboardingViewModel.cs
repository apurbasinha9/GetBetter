using GetBetter.Models.Domain;

namespace GetBetter.Models;

public class OnboardingChecklistViewModel
{
    public List<OnboardingCategoryOption> Options { get; set; } = new();
}

public class OnboardingCategoryOption
{
    public GoalCategory Category { get; set; }
    public string Prompt { get; set; } = null!;
    public bool Selected { get; set; }
}

public class OnboardingDetailsViewModel
{
    public List<OnboardingGoalEntry> Entries { get; set; } = new();
}

public class OnboardingGoalEntry
{
    public GoalCategory Category { get; set; }
    public string DefaultName { get; set; } = null!;
    public string DefaultUnit { get; set; } = null!;

    public string? Name { get; set; }
    public string? Unit { get; set; }
    public decimal? TargetValue { get; set; }

    public DateOnly? StartDate { get; set; }
    public DateOnly? TargetDate { get; set; }
}
