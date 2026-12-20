using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;

namespace SkillConnect.Practice.Services
{
    public class ProjectService : IProjectService
    {
        private List<Project> _projects = new List<Project>
        {
            new Project { Id = 1,Title="LinkedIn Clone", Category="Backend", Budget=3000, IsActive = true, Skills = new List<string> { "C#", "PostgreSQL" },CreatedAt= new DateTime(2025,12,19), Description="Test",},
            new Project { Id = 2, Title = "Music Platform", Category = "Fullstack", Budget = 4500, IsActive = true, Skills = new List<string> { "C#", "React" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" },
            new Project { Id = 3, Title = "Portfolio", Category = "Frontend", Budget = 500, IsActive = false, Skills = new List<string> { "React", "CSS" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" },
            new Project { Id = 4, Title = "Chat Application", Category = "Backend", Budget = 2000, IsActive = true, Skills = new List<string> { "C#", "SignalR" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" },
            new Project { Id = 5, Title = "Online Shop", Category = "Fullstack", Budget = 6000, IsActive = true, Skills = new List<string> { "C#", "React" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" },
            new Project { Id = 6, Title = "Weather App", Category = "Frontend", Budget = 800, IsActive = true, Skills = new List<string> { "TypeScript" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" },
            new Project { Id = 7, Title = "Banking API", Category = "Backend", Budget = 8000, IsActive = false, Skills = new List<string> { "C#", "PostgreSQL" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" },
            new Project { Id = 8, Title = "Task Manager", Category = "Fullstack", Budget = 1500, IsActive = true, Skills = new List<string> { "React", "C#" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" },
            new Project { Id = 9, Title = "Analytics Dashboard", Category = "Frontend", Budget = 2500, IsActive = true, Skills = new List<string> { "React", "TypeScript" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" },
            new Project { Id = 10, Title = "Job Platform", Category = "Backend", Budget = 5000, IsActive = true, Skills = new List<string> { "C#", "Redis" }, CreatedAt = new DateTime(2025, 12, 19), Description = "Test" }
        };
        public PagedResult<ProjectDto> GetAll(ProjectFilterDto filter)
        {
            //IEnumerable<Project> query = _projects;
            IQueryable<Project> query = _projects.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Search))
            {
                query = query.Where(x => x.Title.Contains(filter.Search, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(filter.Category))
            {
                query = query.Where(x => x.Category.Contains(filter.Category, StringComparison.OrdinalIgnoreCase));
            }
            if (!string.IsNullOrEmpty(filter.Skill))
            {
                query = query.Where(x => x.Skills.Any(s=>s.Contains(filter.Skill, StringComparison.OrdinalIgnoreCase)));
            }

            if (filter.MinBudget!=null)
            {
                query = query.Where(x => x.Budget >= filter.MinBudget);
            }
            if (filter.MaxBudget!=null)
            {
                query = query.Where(x => x.Budget <= filter.MaxBudget);
            }
            if (filter.isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == filter.isActive);
            }

            if (string.Equals(filter.SortBy, "id", StringComparison.OrdinalIgnoreCase))
            {
                query = filter.Descending ? query.OrderByDescending(x => x.Id) : query.OrderBy(x => x.Id);
            }
            if (string.Equals(filter.SortBy, "budget", StringComparison.OrdinalIgnoreCase))
            {
                query = filter.Descending ? query.OrderByDescending(x => x.Budget) : query.OrderBy(x => x.Budget);
            }
            if (string.Equals(filter.SortBy, "title", StringComparison.OrdinalIgnoreCase))
            {
                query = filter.Descending ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title);
            }
            if (string.Equals(filter.SortBy, "createdAt", StringComparison.OrdinalIgnoreCase))
            {
                query = filter.Descending ? query.OrderByDescending(x => x.CreatedAt) : query.OrderBy(x => x.CreatedAt);
            }

            int total = query.Count();
            int totalPages = (int)Math.Ceiling((double)total / filter.PageSize);

            var PaginatedProjects = query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize);

            var dtos = PaginatedProjects.Select(x => new ProjectDto
            {
                Id = x.Id,
                Title = x.Title,
                Category = x.Category,
                Budget = x.Budget,
                Skills = x.Skills,
            });

            return new PagedResult<ProjectDto> { Items = dtos.ToList(), Page=filter.Page, PageSize=filter.PageSize, TotalCount = total, TotalPages=totalPages};
        }

        public List<string> GetAllSkills()
        {
            return _projects.SelectMany(x => x.Skills).Distinct().OrderBy(x=>x).ToList();
        }

        public ProjectStatisticsDto GetStatistics()
        {
            int total = _projects.Count();
            int active = _projects.Count(x => x.IsActive == true);
            return new ProjectStatisticsDto
            {
                TotalCount = total,
                ActiveCount = active,
                InActiveCount = total - active,
                AvgBudget = _projects.Sum(x => x.Budget) / _projects.Count(),
                MaxBudget = _projects.Max(x => x.Budget),
                MinBudget = _projects.Min(x => x.Budget),
                TotalBudget = _projects.Sum(x=>x.Budget),
                Categories = _projects.GroupBy(x=>x.Category).Select(g=>new CategoryStatisticsDto { Category=g.Key, Count = g.Count(), AverageBudget= g.Average(p=>p.Budget) }).ToList(),
            };
        }

        public ProjectDto? GetByID(int id)
        {
            var p = _projects.FirstOrDefault(x => x.Id == id);
            if (p==null)
                return null;
            return new ProjectDto { Id = p.Id, Category = p.Category, Budget = p.Budget, Title = p.Title, Skills = p.Skills };
        }
    }
}
