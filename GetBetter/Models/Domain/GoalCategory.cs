using System.ComponentModel.DataAnnotations;

namespace GetBetter.Models.Domain;

public enum GoalCategory
{
    Debt,
    Savings,
    Investments,

    [Display(Name = "Bad Habit")]
    BadHabit,

    Gym
}

public static class GoalCategoryExtensions
{
    public static string DisplayName(this GoalCategory category)
    {
        var field = category.GetType().GetField(category.ToString());
        var display = field?.GetCustomAttributes(typeof(DisplayAttribute), false)
            .OfType<DisplayAttribute>()
            .FirstOrDefault();

        return display?.Name ?? category.ToString();
    }
}
