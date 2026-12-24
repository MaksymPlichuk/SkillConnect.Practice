using SkillConnect.Practice.Models;

namespace SkillConnect.Practice.Repositories
{
    public interface IProjectRepository : IRepository<Project>
    {
        Task<bool> ExistsAsync(int id);
        IQueryable<Project> GetByCompany(int companyId);
    }
}
