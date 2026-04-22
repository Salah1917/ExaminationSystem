using ExamSystem.Domain.Entities.Diplomas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Persistence.Configurations.QuizAttempt
{
    public class QuizAttemptConfiguration : IEntityTypeConfiguration<Domain.Entities.Attempts.QuizAttempt>
    {
        public void Configure(EntityTypeBuilder<Domain.Entities.Attempts.QuizAttempt> builder)
        {

            builder
                .HasOne(a => a.Student)
                .WithMany(s => s.QuizAttempts)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder
                .HasOne(a => a.Quiz)
                .WithMany(q => q.QuizAttempts)
                .HasForeignKey(a => a.QuizId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
