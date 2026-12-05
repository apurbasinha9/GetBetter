using GetBetter.Data;
using GetBetter.Models;
using GetBetter.Models.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GetBetter.Controllers;

[Authorize]
public class GoalsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager) : Controller
{
    private string CurrentUserId => userManager.GetUserId(User)!;

    public async Task<IActionResult> Index(int? id)
    {
        var goals = await db.Goals
            .Include(g => g.Reminders)
            .Include(g => g.DebtAccounts)
            .Where(g => g.UserId == CurrentUserId)
            .OrderBy(g => g.Category)
            .ThenBy(g => g.Name)
            .ToListAsync();

        var model = new GoalsDashboardViewModel
        {
            AllGoals = goals,
            SelectedGoal = id.HasValue ? goals.FirstOrDefault(g => g.Id == id.Value) : null
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new GoalViewModel { StartDate = DateOnly.FromDateTime(DateTime.UtcNow) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(GoalViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var goal = new Goal
        {
            UserId = CurrentUserId,
            Category = model.Category,
            Name = model.Name,
            Unit = model.Unit,
            TargetValue = model.TargetValue,
            CurrentValue = model.CurrentValue,
            StartDate = model.StartDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
            TargetDate = model.TargetDate,
            CreatedAt = DateTime.UtcNow
        };

        db.Goals.Add(goal);
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { id = goal.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == CurrentUserId);
        if (goal is null)
        {
            return NotFound();
        }

        var model = new GoalViewModel
        {
            Id = goal.Id,
            Category = goal.Category,
            Name = goal.Name,
            Unit = goal.Unit,
            TargetValue = goal.TargetValue,
            CurrentValue = goal.CurrentValue,
            StartDate = goal.StartDate,
            TargetDate = goal.TargetDate
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(GoalViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == model.Id && g.UserId == CurrentUserId);
        if (goal is null)
        {
            return NotFound();
        }

        goal.Category = model.Category;
        goal.Name = model.Name;
        goal.Unit = model.Unit;
        goal.TargetValue = model.TargetValue;
        goal.CurrentValue = model.CurrentValue;
        goal.StartDate = model.StartDate;
        goal.TargetDate = model.TargetDate;

        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { id = goal.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == CurrentUserId);
        if (goal is null)
        {
            return NotFound();
        }

        db.Goals.Remove(goal);
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogProgress(int goalId, decimal value, string? note)
    {
        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == goalId && g.UserId == CurrentUserId);
        if (goal is null)
        {
            return NotFound();
        }

        goal.CurrentValue = value;
        db.ProgressEntries.Add(new ProgressEntry
        {
            GoalId = goal.Id,
            Value = value,
            RecordedAt = DateTime.UtcNow,
            Note = note
        });

        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { id = goal.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogRelapse(int goalId, DateOnly? date)
    {
        var goal = await db.Goals.FirstOrDefaultAsync(
            g => g.Id == goalId && g.UserId == CurrentUserId && g.Category == GoalCategory.BadHabit);

        if (goal is null)
        {
            return NotFound();
        }

        var relapseDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);

        db.ProgressEntries.Add(new ProgressEntry
        {
            GoalId = goal.Id,
            Value = 0,
            RecordedAt = DateTime.SpecifyKind(relapseDate.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc),
            Note = "Relapse logged"
        });

        goal.StartDate = relapseDate;
        goal.CurrentValue = 0;

        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { id = goal.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddDebtAccount(int goalId, string bankName, decimal amount, decimal? interestRate)
    {
        var goal = await db.Goals
            .Include(g => g.DebtAccounts)
            .FirstOrDefaultAsync(g => g.Id == goalId && g.UserId == CurrentUserId && g.Category == GoalCategory.Debt);

        if (goal is null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(bankName) && amount > 0)
        {
            goal.DebtAccounts.Add(new DebtAccount
            {
                BankName = bankName.Trim(),
                Amount = amount,
                InterestRate = interestRate,
                CreatedAt = DateTime.UtcNow
            });

            goal.CurrentValue = goal.DebtAccounts.Sum(d => d.Amount);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new { id = goalId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveDebtAccount(int id, int goalId)
    {
        var goal = await db.Goals
            .Include(g => g.DebtAccounts)
            .FirstOrDefaultAsync(g => g.Id == goalId && g.UserId == CurrentUserId && g.Category == GoalCategory.Debt);

        if (goal is null)
        {
            return NotFound();
        }

        var account = goal.DebtAccounts.FirstOrDefault(d => d.Id == id);
        if (account is not null)
        {
            goal.DebtAccounts.Remove(account);
            db.DebtAccounts.Remove(account);
            goal.CurrentValue = goal.DebtAccounts.Sum(d => d.Amount);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new { id = goalId });
    }

    [HttpGet]
    public async Task<IActionResult> EditDebtAccount(int id)
    {
        var account = await db.DebtAccounts
            .Include(d => d.Goal)
            .FirstOrDefaultAsync(d => d.Id == id && d.Goal.UserId == CurrentUserId && d.Goal.Category == GoalCategory.Debt);

        if (account is null)
        {
            return NotFound();
        }

        var model = new DebtAccountViewModel
        {
            Id = account.Id,
            GoalId = account.GoalId,
            BankName = account.BankName,
            Amount = account.Amount,
            InterestRate = account.InterestRate
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDebtAccount(DebtAccountViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var goal = await db.Goals
            .Include(g => g.DebtAccounts)
            .FirstOrDefaultAsync(g => g.Id == model.GoalId && g.UserId == CurrentUserId && g.Category == GoalCategory.Debt);

        if (goal is null)
        {
            return NotFound();
        }

        var account = goal.DebtAccounts.FirstOrDefault(d => d.Id == model.Id);
        if (account is null)
        {
            return NotFound();
        }

        account.BankName = model.BankName.Trim();
        account.Amount = model.Amount;
        account.InterestRate = model.InterestRate;

        goal.CurrentValue = goal.DebtAccounts.Sum(d => d.Amount);
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Index), new { id = model.GoalId });
    }
}
