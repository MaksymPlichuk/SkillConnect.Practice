using Microsoft.EntityFrameworkCore;
using SkillConnect.Practice.Models;

namespace SkillConnect.Practice.Data.Configurations
{
    public class DeveloperConfiguration : IEntityTypeConfiguration<Developer>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Developer> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Fullname).IsRequired().HasMaxLength(100);

            builder.HasMany(x => x.ProjectMembers).WithOne(x => x.DeveloperProject).HasForeignKey(x => x.DeveloperId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
