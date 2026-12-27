using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillConnect.Application.Interfaces;
using SkillConnect.Domain.Entities;
using SkillConnect.Infrastructure.Identity;
using SkillConnect.Practice.Models;

namespace SkillConnect.Infrastructure.Persistance
{
    public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<int>,int>, IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyProfile> CompanyProfiles { get; set; }
        public DbSet<Developer> Developers { get; set; }
        public DbSet<ProjectMember> ProjectMembers { get; set; }
        public DbSet<RefreshSession> RefreshSessions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
