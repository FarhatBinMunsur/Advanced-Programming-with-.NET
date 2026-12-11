using _3TA_App.DAL.EF;
using _3TA_App.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace _3TA_App.DAL
{
    public static class DependencyInjection
    {
        
            public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
            {
                services.AddDbContext<AppDbContext>(o => o.UseSqlServer(connectionString));
                services.AddScoped<IUserRepository, UserRepository>();
                return services;
            }
        
    }
}
