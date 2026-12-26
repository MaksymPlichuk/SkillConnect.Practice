using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SkillConnect.Application.Interfaces;
using SkillConnect.Infrastructure.Persistance;
using SkillConnect.Infrastructure.Queries;
using SkillConnect.Infrastructure.Repositories;
using SkillConnect.Practice.Repositories;
namespace SkillConnect.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
            services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ICompanyRepository, CompanyRepository>();
            services.AddScoped<IProjectQueries, ProjectQueries>();
            return services;
        }
    }
}
