using ExamSystem.Domain.Entities.Users;
using ExamSystem.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamSystem.Infrastructure.Persistence.Configurations.Auth
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {

            builder
            .HasOne<ApplicationUser>()
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Token)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.TokenHash)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(x => x.ExpiresAt)
                .IsRequired();

            builder.Property(x => x.IsUsed)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.IsRevoked)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasIndex(x => x.UserId)
                .HasFilter("[IsRevoked] = 0 AND [IsUsed] = 0");

            builder.HasIndex(x => x.ExpiresAt);

            builder.HasIndex(x => x.TokenHash).IsUnique();
        }
    }
}
