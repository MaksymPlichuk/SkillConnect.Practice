using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillConnect.Practice.Data;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using SkillConnect.Practice.Repositories;

namespace SkillConnect.Practice.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IRepository<Company> _repository;
        public CompanyService(IRepository<Company> repository)
        {
            _repository = repository;
        }

        public async Task<List<CompanyDto>> GetAllAsync()
        {
            var dtos = _repository.Query().Include(c => c.Projects).Include(c => c.Profile).Select(c => new CompanyDto
            {
                Id = c.Id,
                Name = c.Name,
                Profile = c.Profile == null ? null : new CompanyProfileDto { Id = c.Profile.Id, Description = c.Profile.Description, Website = c.Profile.Website },
                Projects = c.Projects.Select(x => new ProjectDto { Id = x.Id, Title = x.Title, Budget = x.Budget, Category = x.Category, Skills = x.Skills }).ToList()
            });
            return await dtos.ToListAsync();
        }

        public async Task<List<ProjectDto>> GetProjById(int id)
        {
            var dtos = _repository.Query().Where(c => c.Id == id).SelectMany(c => c.Projects)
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
