using GetBetter.Data;
using GetBetter.Models;
using GetBetter.Models.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GetBetter.Controllers;

[Authorize]
public class OnboardingController(ApplicationDbContext db, UserManager<ApplicationUser> userManager) : Controller
{
    private static List<OnboardingGoalEntry> BuildDefaultEntries() =>
    [
        new()
        {
            Category = GoalCategory.Debt,
            Prompt = "I have debt I want to pay off",
            DefaultName = "Pay off debt",
            DefaultUnit = "$"
        },
        new()
        {
            Category = GoalCategory.Savings,
            Prompt = "I want to build up savings",
            DefaultName = "Build savings",
            DefaultUnit = "$"
        },
        new()
        {
            Category = GoalCategory.Investments,
            Prompt = "I want to grow my investments",
            DefaultName = "Grow investments",
            DefaultUnit = "$"
        },
        new()
        {
            Category = GoalCategory.BadHabit,
            Prompt = "I want to quit or cut down a bad habit",
            DefaultName = "Break a bad habit",
            DefaultUnit = "days clean"
        },
        new()
        {
            Category = GoalCategory.Gym,
            Prompt = "I want to go to the gym regularly",
            DefaultName = "Go to the gym",
            DefaultUnit = "sessions"
        }
    ];

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is { HasCompletedOnboarding: true })
        {
            return RedirectToAction("Index", "Goals");
        }

        return View(new OnboardingViewModel { Entries = BuildDefaultEntries() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(OnboardingViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        foreach (var entry in model.Entries)
        {
            if (!entry.Enabled || entry.TargetValue is not > 0)
            {
                continue;
            }

            db.Goals.Add(new Goal
            {
                UserId = user.Id,
                Category = entry.Category,
                Name = string.IsNullOrWhiteSpace(entry.Name) ? entry.DefaultName : entry.Name,
                Unit = string.IsNullOrWhiteSpace(entry.Unit) ? entry.DefaultUnit : entry.Unit,
                TargetValue = entry.TargetValue.Value,
                CurrentValue = 0,
                CreatedAt = DateTime.UtcNow
            });
        }

        user.HasCompletedOnboarding = true;
        await userManager.UpdateAsync(user);
        await db.SaveChangesAsync();

        return RedirectToAction("Index", "Goals");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Skip()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        user.HasCompletedOnboarding = true;
        await userManager.UpdateAsync(user);

        return RedirectToAction("Index", "Goals");
    }
}
