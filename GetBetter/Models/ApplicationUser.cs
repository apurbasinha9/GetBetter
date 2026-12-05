using Microsoft.AspNetCore.Identity;

namespace GetBetter.Models;

public class ApplicationUser : IdentityUser
{
    public ICollection<Domain.Goal> Goals { get; set; } = new List<Domain.Goal>();
}
