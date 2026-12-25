using Microsoft.Extensions.DependencyInjection;
using SkillConnect.Practice.Services;
using System;
using System.Collections.Generic;
using System.Text;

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
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            return services;
        }
    }
}
