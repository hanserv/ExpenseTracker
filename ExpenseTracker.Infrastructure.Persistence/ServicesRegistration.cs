using ExpenseTracker.Infrastructure.Persistence.Contexts;
using ExpenseTracker.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ToDoList.Core.Domain.Interfaces;

namespace ExpenseTracker.Infrastructure.Persistence
{
    public static class ServicesRegistration
    {
        // Extension Method - Kind of Decorator Pattern
        public static void AddPersistenceLayerIoc(this IServiceCollection services, IConfiguration configuration)
        {
            #region Contexts
            services.AddDbContext<ExpenseTrackerContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    m => m.MigrationsAssembly(typeof(ExpenseTrackerContext).Assembly.FullName)));

            #endregion

            #region Repositories Ioc
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            #endregion
        }
    }
}
