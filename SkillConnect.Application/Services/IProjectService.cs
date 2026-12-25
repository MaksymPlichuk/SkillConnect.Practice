using SkillConnect.Practice.Dtos;

namespace SkillConnect.Practice.Services
{
    public interface IProjectService
    {
        //Task<PagedResult<ProjectDto>> GetAllAsync(ProjectFilterDto filter);

        Task<ProjectStatisticsDto> GetStatisticsAsync();

        Task<List<string>> GetAllSkillsAsync();

        //Task<ProjectDto?> GetByIdAsync(int id);


        Task<ProjectDto> CreateAsync(CreateProjectDto dto);

        //Task<bool> UpdateAsync(int id, UpdateProjectDto dto);

        Task<bool> DeleteAsync(int id);

        //Task TestTracking(int id);

        //Task<List<ProjectDetailsDto>> GetProjectDetailsAsync(int id);
    }
}
