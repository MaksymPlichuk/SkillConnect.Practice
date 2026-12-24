using SkillConnect.Practice.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillConnect.Application.Interfaces
{
    public interface IProjectQueries
    {
        Task<PagedResult<ProjectDto>> GetAllAsync(ProjectFilterDto filter);

        Task<ProjectStatisticsDto> GetStatisticsAsync();

        Task<List<string>> GetAllSkillsAsync();

        Task<ProjectDto?> GetByIdAsync(int id);

        Task<List<ProjectDetailsDto>> GetProjectDetailsAsync(int id);
    }
}
