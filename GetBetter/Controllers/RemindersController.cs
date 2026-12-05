using GetBetter.Data;
using GetBetter.Models;
using GetBetter.Models.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GetBetter.Controllers;

[Authorize]
public class RemindersController(ApplicationDbContext db, UserManager<ApplicationUser> userManager) : Controller
{
    private string CurrentUserId => userManager.GetUserId(User)!;

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReminderViewModel model)
    {
        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == model.GoalId && g.UserId == CurrentUserId);
        if (goal is null)
        {
            return NotFound();
        }

        if (model.Frequency == ReminderFrequency.OneTime && model.DueDate is null)
        {
            ModelState.AddModelError(nameof(model.DueDate), "Due date is required for a one-time reminder.");
        }

        if (!ModelState.IsValid)
        {
            return RedirectToAction("Index", "Goals");
        }

        db.Reminders.Add(new Reminder
        {
            GoalId = goal.Id,
            Frequency = model.Frequency,
            TimeOfDay = model.TimeOfDay,
            DueDate = model.Frequency == ReminderFrequency.OneTime ? model.DueDate : null,
            IsActive = true
        });

        await db.SaveChangesAsync();

        return RedirectToAction("Index", "Goals");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var reminder = await db.Reminders
            .Include(r => r.Goal)
            .FirstOrDefaultAsync(r => r.Id == id && r.Goal.UserId == CurrentUserId);

        if (reminder is null)
        {
            return NotFound();
        }

        reminder.IsActive = !reminder.IsActive;
        await db.SaveChangesAsync();

        return RedirectToAction("Index", "Goals");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var reminder = await db.Reminders
            .Include(r => r.Goal)
            .FirstOrDefaultAsync(r => r.Id == id && r.Goal.UserId == CurrentUserId);

        if (reminder is null)
        {
            return NotFound();
        }

        db.Reminders.Remove(reminder);
        await db.SaveChangesAsync();

        return RedirectToAction("Index", "Goals");
    }
}
