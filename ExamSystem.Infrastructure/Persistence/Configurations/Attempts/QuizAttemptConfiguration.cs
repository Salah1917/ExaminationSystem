using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Persistence.Configurations.Attempts
{
    public class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
    {
        public void Configure(EntityTypeBuilder<QuizAttempt> builder)
        {
            

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.StartTime)
                .IsRequired();

            builder.Property(x => x.Deadline)
                .IsRequired();

            builder.Property(x => x.SubmittedAt)
                .IsRequired(false);

            builder.Property(x => x.Score)
                .HasPrecision(5, 2);

            builder.Property(x => x.Passed)
                .IsRequired(false);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasIndex(x => new { x.StudentId, x.QuizId })
                .IsUnique()
                .HasFilter("[Status] = 'InProgress' AND [IsDeleted] = 0");

            builder.HasIndex(x => new { x.StudentId, x.SubmittedAt });

            builder.HasIndex(x => new { x.QuizId, x.Status });

            builder.HasOne(x => x.Student)
                .WithMany(x => x.QuizAttempts)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Quiz)
                .WithMany(x => x.QuizAttempts)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.AttemptAnswers)
                .WithOne(x => x.Attempt)
                .HasForeignKey(x => x.AttemptId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
