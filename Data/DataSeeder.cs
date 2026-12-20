using Microsoft.EntityFrameworkCore;
using SkillConnect.Practice.Models;

namespace SkillConnect.Practice.Data
{
    public class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.Projects.AnyAsync())
                return;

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
    }
}
