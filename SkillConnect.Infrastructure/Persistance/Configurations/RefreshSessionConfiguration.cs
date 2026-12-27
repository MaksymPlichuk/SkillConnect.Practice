
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillConnect.Domain.Entities;
using SkillConnect.Infrastructure.Identity;

namespace SkillConnect.Infrastructure.Persistance.Configurations
{
    public class RefreshSessionConfiguration : IEntityTypeConfiguration<RefreshSession>
    {
        public void Configure(EntityTypeBuilder<RefreshSession> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TokenHash)
                .HasMaxLength(64)
                .IsRequired()
                .IsConcurrencyToken();

            builder.Property(x => x.RevokedAtUtc)
                .IsConcurrencyToken();

            builder.HasIndex(x => x.TokenHash)
                .IsUnique();

            builder.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
