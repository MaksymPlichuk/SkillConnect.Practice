using Microsoft.Extensions.DependencyInjection;
using SkillConnect.Practice.Repositories;
using Microsoft.EntityFrameworkCore;
using SkillConnect.Infrastructure.Persistance;
namespace SkillConnect.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }
    }
}
