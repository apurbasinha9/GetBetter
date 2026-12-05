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
    private const string SelectedCategoriesKey = "Onboarding.SelectedCategories";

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
        var selected = model.Options.Where(o => o.Selected).Select(o => (int)o.Category).ToList();

        if (selected.Count == 0)
        {
            return await Skip();
        }

        TempData[SelectedCategoriesKey] = string.Join(',', selected);
        return RedirectToAction(nameof(Details));
    }

    [HttpGet]
    public IActionResult Details()
    {
        if (TempData[SelectedCategoriesKey] is not string raw || string.IsNullOrWhiteSpace(raw))
        {
            return RedirectToAction(nameof(Index));
        }

        TempData.Keep(SelectedCategoriesKey);

        var categories = raw.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => (GoalCategory)int.Parse(s));

        var model = new OnboardingDetailsViewModel
        {
            Entries = categories.Select(c => new OnboardingGoalEntry
            {
                Category = c,
                DefaultName = CategoryInfo[c].DefaultName,
                DefaultUnit = CategoryInfo[c].DefaultUnit
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Details(OnboardingDetailsViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        foreach (var entry in model.Entries)
        {
            if (entry.TargetValue is not > 0)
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
                StartDate = entry.StartDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
                TargetDate = entry.TargetDate,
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
