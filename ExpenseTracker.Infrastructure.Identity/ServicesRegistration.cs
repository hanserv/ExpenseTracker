using ExpenseTracker.Core.Application.Interfaces;
using ExpenseTracker.Infrastructure.Identity.Contexts;
using ExpenseTracker.Infrastructure.Identity.Entities;
using ExpenseTracker.Infrastructure.Identity.Seeds;
using ExpenseTracker.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExpenseTracker.Infrastructure.Identity
{
    public static class ServicesRegistration
    {
        // Extension Method - Kind of Decorator Pattern
        public static void AddIdentityLayerIocForWebApp(this IServiceCollection services, IConfiguration configuration)
        {
            ContextConfiguration(services, configuration);

            #region Identity

            services.Configure<IdentityOptions>(opt =>
            {
                opt.Password.RequiredLength = 5;
                opt.Password.RequireUppercase = true;
                opt.Password.RequireLowercase = true;
                opt.Password.RequireDigit = true;
                opt.Password.RequireNonAlphanumeric = false;

                opt.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                opt.Lockout.MaxFailedAccessAttempts = 5;

                opt.User.RequireUniqueEmail = true;
                opt.SignIn.RequireConfirmedEmail = false;
            });

            services.AddIdentityCore<AppUser>()
                    .AddRoles<IdentityRole>()
                    .AddSignInManager()
                    .AddEntityFrameworkStores<IdentityContext>()
                    .AddTokenProvider<DataProtectorTokenProvider<AppUser>>(TokenOptions.DefaultProvider);

            services.Configure<DataProtectionTokenProviderOptions>(opt =>
            {
                // Tiempo de vida de tokens de acciones sensibles como confirmar correo.
                opt.TokenLifespan = TimeSpan.FromHours(12);
            });

            services.AddAuthentication(opt =>
            {
                opt.DefaultScheme = IdentityConstants.ApplicationScheme;
                opt.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
                opt.DefaultSignInScheme = IdentityConstants.ApplicationScheme;
            }).AddCookie(IdentityConstants.ApplicationScheme,opt =>
            {
                opt.ExpireTimeSpan = TimeSpan.FromMinutes(180);
                opt.LoginPath = "/Auth";
                opt.AccessDeniedPath = "/Auth/AccessDenied";
            });

            #endregion

            #region Services
            services.AddScoped<IAccountServiceForWebApp, AccountServiceForWebApp>();
            #endregion
        }

        public async static Task RunIdentitySeedAsync(this IServiceProvider service)
        {
            using (var scope = service.CreateScope())
            {
                var servicesProvider = scope.ServiceProvider;
                var userManager = servicesProvider.GetRequiredService<UserManager<AppUser>>();
                var roleManager = servicesProvider.GetRequiredService<RoleManager<IdentityRole>>();

                await DefaultRoles.SeedAsync(roleManager);
                await DefaultAdminUser.SeedAsync(userManager);
                await DefaultRegularUser.SeedAsync(userManager);
            }
        }

        #region Private Methods
        private static void ContextConfiguration(IServiceCollection services,IConfiguration configuration)
        {
            #region General Configurations
            services.AddDbContext<IdentityContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    m => m.MigrationsAssembly(typeof(IdentityContext).Assembly.FullName)));

            #endregion
        }
        #endregion
    }
}
