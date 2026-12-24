using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillConnect.Practice.Models;

namespace SkillConnect.Infrastructure.Persistance.Configurations
{
    public class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMember>
    {
        public void Configure(EntityTypeBuilder<ProjectMember> builder)
        {
            builder.HasKey(x => new {x.ProjectId, x.DeveloperId}); //Composite Primary Key

            builder.Property(x => x.Role).IsRequired().HasMaxLength(50);
        }
    }
}
