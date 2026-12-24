using Microsoft.EntityFrameworkCore;
using SkillConnect.Application.Interfaces;
using SkillConnect.Infrastructure.Persistance;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using SkillConnect.Practice.Repositories;

namespace SkillConnect.Infrastructure.Repositories
{
    public class CompanyRepository : Repository<Company>, ICompanyRepository
    {
        public CompanyRepository(AppDbContext context) : base(context)
        {
        }
        public async Task<List<CompanyDto>> GetAllAsync()
        {
            return await _dbSet.AsNoTracking().Include(c => c.Projects).Include(c => c.Profile).Select(c => new CompanyDto
            {
                Id = c.Id,
                Name = c.Name,
                Profile = c.Profile == null ? null : new CompanyProfileDto { Id = c.Profile.Id, Description = c.Profile.Description, Website = c.Profile.Website },
                Projects = c.Projects.Select(x => new ProjectDto { Id = x.Id, Title = x.Title, Budget = x.Budget, Category = x.Category, Skills = x.Skills }).ToList()
            }).ToListAsync();
        }

        public async Task<List<ProjectDto>> GetProjById(int id)
        {
            return await _dbSet.AsNoTracking().Where(c => c.Id == id).SelectMany(c => c.Projects)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Category = p.Category,
                    Budget = p.Budget,
                    Skills = p.Skills
                }).ToListAsync();
        }
    }
}
