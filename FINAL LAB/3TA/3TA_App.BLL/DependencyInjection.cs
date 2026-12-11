using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using _3TA_App.DAL;
using _3TA_App.BLL.Services;

namespace _3TA_App.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);   // BLL wires up the DAL
            services.AddScoped<IUserServices, UserServices>();
            return services;
        }
    }
}
