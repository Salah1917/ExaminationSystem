using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Persistence.Configurations.Quizzes
{
    public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
    {
        public void Configure(EntityTypeBuilder<Quiz> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Instructions)
                .HasMaxLength(2000);

            builder.Property(x => x.DurationMinutes)
                .IsRequired();

            builder.Property(x => x.PassScore)
                .HasPrecision(5, 2)
                .HasDefaultValue(60m)
                .IsRequired();

            builder.Property(x => x.MaxAttempts)
                .IsRequired(false);

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.PublishedAt)
                .IsRequired(false);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.Property(x => x.DeletedAt)
                .IsRequired(false);

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasIndex(x => new { x.DiplomaId, x.Status });
            builder.HasIndex(x => x.Status);

            builder.HasOne(x => x.Diploma)
                .WithMany(x => x.Quizzes)
                .HasForeignKey(x => x.DiplomaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Questions)
                .WithOne(x => x.Quiz)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.QuizAttempts)
                .WithOne(x => x.Quiz)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
