using FluentValidation;
using SkillConnect.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;
using SkillConnect.Practice.Services;

namespace SkillConnect.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IOperationService, OperationService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<ICompanyService, CompanyService>();
            services.AddScoped<IProjectMemberService, ProjectMemberService>();

            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);

                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
            return services;
        }
    }
}
