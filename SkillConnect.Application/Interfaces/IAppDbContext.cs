using Microsoft.EntityFrameworkCore;
using SkillConnect.Domain.Entities;
using SkillConnect.Practice.Models; 
namespace SkillConnect.Application.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<Project> Projects { get; }
        DbSet<ProjectMember> ProjectMembers { get; }
        DbSet<Developer> Developers { get; }
        DbSet<RefreshSession> RefreshSessions { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
