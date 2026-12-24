using Microsoft.EntityFrameworkCore;
using SkillConnect.Practice.Models;
using System.Runtime.InteropServices;

namespace SkillConnect.Infrastructure.Persistance.Seeder
{
    public class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!(await context.Projects.AnyAsync()))
            {
                var createdAt = new DateTime(2025, 12, 19, 0, 0, 0, DateTimeKind.Utc);
                List<Project> projects = new List<Project>
                {
                    new Project("LinkedIn Clone", "Backend", 3000, "Test", "Admin", true, ["C#", "PostgreSQL"], createdAt: createdAt),
                    new Project("Music Platform", "Fullstack", 4500, "Test", "Admin", true, ["C#", "React"], createdAt: createdAt),
                    new Project("Portfolio", "Frontend", 500, "Test", "Admin", false, ["React", "CSS"], createdAt: createdAt),
                    new Project("Chat Application", "Backend", 2000, "Test", "Admin", true, ["C#", "SignalR"], createdAt: createdAt),
                    new Project("Online Shop", "Fullstack", 6000, "Test", "Admin", true, ["C#", "React"], createdAt: createdAt),
                    new Project("Weather App", "Frontend", 800, "Test", "Admin", true, ["TypeScript"], createdAt: createdAt),
                    new Project("Banking API", "Backend", 8000, "Test", "Admin", false, ["C#", "PostgreSQL"], createdAt: createdAt),
                    new Project("Task Manager", "Fullstack", 1500, "Test", "Admin", true, ["React", "C#"], createdAt: createdAt),
                    new Project("Analytics Dashboard", "Frontend", 2500, "Test", "Admin", true, ["React", "TypeScript"], createdAt: createdAt),
                    new Project("Job Platform", "Backend", 5000, "Test", "Admin", true, ["C#", "Redis"], createdAt: createdAt)
                };

                await context.Projects.AddRangeAsync(projects);
                await context.SaveChangesAsync();
            }
            if (!(await context.Companies.AnyAsync()))
            {

                var projects = await context.Projects.ToDictionaryAsync(x => x.Title);


                List<Company> companies = new List<Company>
                {
                    new Company {Name="TechSoft", Profile = new CompanyProfile { Description = "Software engineering and backend solutions.", Website = "https://techsoft.example.com"},
                        Projects={ projects["LinkedIn Clone"], projects["Chat Application"], projects["Job Platform"] } 
                    },
                    new Company { Name = "DevStudio", Profile = new CompanyProfile { Description = "Fullstack web applications and product development.", Website = "https://devstudio.example.com" },
                        Projects = { projects["Music Platform"], projects["Online Shop"], projects["Task Manager"] }
                    },
                    new Company { Name = "WebSolutions", Profile = new CompanyProfile { Description = "Frontend interfaces and analytics dashboards.", Website = "https://websolutions.example.com" },
                        Projects = { projects["Portfolio"], projects["Weather App"], projects["Analytics Dashboard"] }
                    }
                };

                var dev1 = new Developer { Fullname = "Maksym" };
                var dev2 = new Developer { Fullname = "Andrii" };
                var dev3 = new Developer { Fullname = "Olena" };

                var projectMembers = new List<ProjectMember>
                 {
                     new ProjectMember { Project = projects["LinkedIn Clone"], DeveloperProject = dev1, Role="QA"  },
                     new ProjectMember { Project = projects["Chat Application"], DeveloperProject = dev1, Role="Dev"},
                     new ProjectMember { Project = projects["Online Shop"], DeveloperProject = dev1, Role="TechLead" },
                     new ProjectMember { Project = projects["Music Platform"], DeveloperProject = dev2, Role="Tester" },
                     new ProjectMember { Project = projects["Analytics Dashboard"], DeveloperProject = dev3, Role="QA" }
                 };
                await context.Companies.AddRangeAsync(companies);
                await context.Developers.AddRangeAsync(dev1,dev2,dev3);
                await context.ProjectMembers.AddRangeAsync(projectMembers);
                await context.SaveChangesAsync();
            }
        }
    }
}
