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
            new Project {Title="LinkedIn Clone", Category="Backend", Budget=3000, IsActive = true, Skills = new List<string> { "C#", "PostgreSQL" },CreatedAt= createdAt, Description="Test",},
            new Project { Title = "Music Platform", Category = "Fullstack", Budget = 4500, IsActive = true, Skills = new List<string> { "C#", "React" }, CreatedAt= createdAt, Description = "Test" },
            new Project { Title = "Portfolio", Category = "Frontend", Budget = 500, IsActive = false, Skills = new List<string> { "React", "CSS" }, CreatedAt= createdAt, Description = "Test" },
            new Project { Title = "Chat Application", Category = "Backend", Budget = 2000, IsActive = true, Skills = new List<string> { "C#", "SignalR" }, CreatedAt= createdAt, Description = "Test" },
            new Project { Title = "Online Shop", Category = "Fullstack", Budget = 6000, IsActive = true, Skills = new List<string> { "C#", "React" }, CreatedAt = createdAt, Description = "Test" },
            new Project { Title = "Weather App", Category = "Frontend", Budget = 800, IsActive = true, Skills = new List<string> { "TypeScript" },CreatedAt= createdAt, Description = "Test" },
            new Project { Title = "Banking API", Category = "Backend", Budget = 8000, IsActive = false, Skills = new List<string> { "C#", "PostgreSQL" },CreatedAt= createdAt, Description = "Test" },
            new Project { Title = "Task Manager", Category = "Fullstack", Budget = 1500, IsActive = true, Skills = new List<string> { "React", "C#" }, CreatedAt = createdAt, Description = "Test" },
            new Project { Title = "Analytics Dashboard", Category = "Frontend", Budget = 2500, IsActive = true, Skills = new List<string> { "React", "TypeScript" },CreatedAt= createdAt, Description = "Test" },
            new Project { Title = "Job Platform", Category = "Backend", Budget = 5000, IsActive = true, Skills = new List<string> { "C#", "Redis" }, CreatedAt= createdAt, Description = "Test" }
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
