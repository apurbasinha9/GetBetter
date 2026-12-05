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
    private static readonly Dictionary<GoalCategory, (string Prompt, string DefaultName, string DefaultUnit)> CategoryInfo = new()
    {
        [GoalCategory.Debt] = ("I have debt I want to pay off", "Pay off debt", "$"),
        [GoalCategory.Savings] = ("I want to build up savings", "Build savings", "$"),
        [GoalCategory.Investments] = ("I want to grow my investments", "Grow investments", "$"),
        [GoalCategory.BadHabit] = ("I want to quit or cut down a bad habit", "Break a bad habit", "days clean"),
        [GoalCategory.Gym] = ("I want to go to the gym regularly", "Go to the gym", "sessions")
    };

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is { HasCompletedOnboarding: true })
        {
            return RedirectToAction("Index", "Goals");
        }

        var model = new OnboardingChecklistViewModel
        {
            Options = CategoryInfo.Select(kvp => new OnboardingCategoryOption
            {
                Category = kvp.Key,
                Prompt = kvp.Value.Prompt
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(OnboardingChecklistViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var selected = model.Options.Where(o => o.Selected).Select(o => o.Category);

        foreach (var category in selected)
        {
            db.Goals.Add(new Goal
            {
                UserId = user.Id,
                Category = category,
                Name = CategoryInfo[category].DefaultName,
                Unit = CategoryInfo[category].DefaultUnit,
                TargetValue = 0,
                CurrentValue = 0,
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                CreatedAt = DateTime.UtcNow
            });
        }

        user.HasCompletedOnboarding = true;
        await userManager.UpdateAsync(user);
        await db.SaveChangesAsync();

        return RedirectToAction("Index", "Goals");
    }
}
