using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Infrastructure.Identity.Entities
{
    public class AppUser : IdentityUser
    {
        public required string Name { get; set; }
        public required string LastName { get; set; }
    }
}
