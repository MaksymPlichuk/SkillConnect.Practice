using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillConnect.Practice.Data;
using SkillConnect.Practice.Dtos;

namespace SkillConnect.Practice.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly AppDbContext _context;
        public CompanyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CompanyDto>> GetAllAsync()
        {
            var dtos = _context.Companies.Include(c => c.Projects).Include(c => c.Profile).Select(c => new CompanyDto
            {
                Id = c.Id,
                Name = c.Name,
                Profile = new CompanyProfileDto { Id = c.Profile.Id, Description = c.Profile.Description, Website = c.Profile.Website },
                Projects = new List<ProjectDto> { }
            });
            return await dtos.ToListAsync();
        }

        public async Task<List<ProjectDto>> GetProjById(int id)
        {
            var dtos = _context.Companies.Where(c => c.Id == id).SelectMany(c => c.Projects)
                .Select(p => new ProjectDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Category = p.Category,
                    Budget = p.Budget,
                    Skills = p.Skills
                });
            return await dtos.ToListAsync();
        }
    }
}
