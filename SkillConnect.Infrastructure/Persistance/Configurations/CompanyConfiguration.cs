using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillConnect.Practice.Models;

namespace SkillConnect.Infrastructure.Persistance.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(100);

            builder.HasOne(x=>x.Profile).WithOne(x=>x.Company).HasForeignKey<CompanyProfile>(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x=>x.Projects).WithOne(x=>x.Company).HasForeignKey(x=>x.CompanyId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
