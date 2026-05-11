using ExpenseTracker.Core.Domain.Common.Enums;
using ExpenseTracker.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Infrastructure.Identity.Seeds
{
    public static class DefaultAdminUser
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager)
        {
            var email = "admin@gmail.com";
            var appUser = new AppUser
            {
                Name = "Lewis",
                LastName = "Hamilton",
                Email = email,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                UserName = "admin"
            };

            var entityUser = await userManager.FindByEmailAsync(email);

            if(entityUser is null)
            {
                await userManager.CreateAsync(appUser,"Admin123");
                await userManager.AddToRoleAsync(appUser, nameof(Roles.Admin));
            }
        }
    }
}
