using Microsoft.AspNetCore.Identity;

namespace GetBetter.Models;

public class ApplicationUser : IdentityUser
{
    public bool HasCompletedOnboarding { get; set; }

    public ICollection<Domain.Goal> Goals { get; set; } = new List<Domain.Goal>();
}
