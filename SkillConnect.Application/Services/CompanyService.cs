using SkillConnect.Application.Interfaces;
using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using SkillConnect.Practice.Repositories;

namespace SkillConnect.Practice.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repository;
        public CompanyService(ICompanyRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CompanyDto>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<ProjectDto>> GetProjById(int id)
        {
            return await _repository.GetProjById(id);
        }
    }
}
