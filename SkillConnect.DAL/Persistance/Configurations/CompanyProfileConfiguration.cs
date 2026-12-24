using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillConnect.Practice.Models;

namespace SkillConnect.Infrastructure.Persistance.Configurations
{
    public class CompanyProfileConfiguration : IEntityTypeConfiguration<CompanyProfile>
    {
        public void Configure(EntityTypeBuilder<CompanyProfile> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Website).HasMaxLength(300);
            builder.Property(x => x.Description).HasMaxLength(300);
        }
    }
}
