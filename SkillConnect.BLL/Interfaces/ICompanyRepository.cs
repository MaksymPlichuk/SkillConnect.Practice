using SkillConnect.Practice.Dtos;
using SkillConnect.Practice.Models;
using SkillConnect.Practice.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Interfaces
{
    public interface ICompanyRepository : IRepository<Company>
    {
        Task<List<CompanyDto>> GetAllAsync();
        Task<List<ProjectDto>> GetProjById(int id);
    }
}
