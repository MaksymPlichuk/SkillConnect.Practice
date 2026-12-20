using SkillConnect.Practice.Dtos;

namespace SkillConnect.Practice.Services
{
    public interface IProjectService
    {
        PagedResult<ProjectDto> GetAll(ProjectFilterDto filter);

        ProjectStatisticsDto GetStatistics();

        List<string> GetAllSkills();

        ProjectDto? GetByID(int id);
    }
}
