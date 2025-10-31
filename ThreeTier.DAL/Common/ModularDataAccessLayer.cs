
using Microsoft.Extensions.DependencyInjection;
using ThreeTier.DAL.Repo.Impelementation;

namespace ThreeTier.DAL.Common
{
    public static class ModularDataAccessLayer
    {
        public static IServiceCollection AddBusinessInDAL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            services.AddScoped<IDepartmentRepo, DepartmentRepo>();
            return services;
        }
    }
}
