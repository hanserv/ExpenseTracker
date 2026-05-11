using ExpenseTracker.Core.Domain.Common.Enums;
using ExpenseTracker.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Infrastructure.Identity.Seeds
{
    public static class DefaultRegularUser
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager)
        {
            var email = "regular@gmail.com";
            var appUser = new AppUser
            {
                Name = "Michelle",
                LastName = "Piantini",
                Email = email,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                UserName = "regular"
            };

            var entityUser = await userManager.FindByEmailAsync(email);

            if(entityUser is null)
            {
                await userManager.CreateAsync(appUser,"Regular123");
                await userManager.AddToRoleAsync(appUser, nameof(Roles.Regular));
            }
        }
    }
}
