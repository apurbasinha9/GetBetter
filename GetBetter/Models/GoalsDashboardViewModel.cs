using GetBetter.Models.Domain;

namespace GetBetter.Models;

public class GoalsDashboardViewModel
{
    public List<Goal> AllGoals { get; set; } = new();
    public Goal? SelectedGoal { get; set; }
}
