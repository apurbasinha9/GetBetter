using System.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using GetBetter.Models;

namespace GetBetter.Controllers;

public class HomeController(UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated ?? false)
        {
            var user = await userManager.GetUserAsync(User);
            if (user is { HasCompletedOnboarding: false })
            {
                return RedirectToAction("Index", "Onboarding");
            }

            return RedirectToAction("Index", "Goals");
        }

        return RedirectToAction("Register", "Account");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}