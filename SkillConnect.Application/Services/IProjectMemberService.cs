using SkillConnect.Practice.Dtos;

namespace SkillConnect.Practice.Services
{
    public interface IProjectMemberService
    {
        Task<bool> AddMemberAsync(int projectId, int developerId, string role);
        Task<bool> RemoveMemberAsync(int projectId, int developerId);
        //Task<ProjectDto?> CreateProjectWithMemberAsync(CreateProjectWithMemberDto dto);
    }
}
