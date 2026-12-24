using Microsoft.EntityFrameworkCore;
using SkillConnect.Infrastructure.Persistance;
using SkillConnect.Practice.Models;

namespace SkillConnect.Practice.Repositories
{
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {

        public ProjectRepository(AppDbContext context) : base(context)
        {
        }

        public Task<bool> ExistsAsync(int id)
        {
            return _dbSet.AnyAsync(x => x.Id == id);
        }

        public IQueryable<Project> GetByCompany(int companyId)
        {
            return Query().Where(x=>x.CompanyId == companyId);
        }
    }
}
