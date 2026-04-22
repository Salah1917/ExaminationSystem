using ExamSystem.Domain.Entities.Diplomas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Persistence.Configurations.Diplomas
{
    public class EnrollmentConfiguration : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder
            .HasOne(e => e.Student)
            .WithMany(s => s.Enrollments)
            .HasForeignKey(e => e.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasKey(x => x.Id);

            builder.Property(x => x.EnrolledAt)
                .IsRequired();

            builder.Property(x => x.Progress)
                .HasPrecision(5, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasIndex(x => new { x.StudentId, x.DiplomaId })
                .IsUnique();

            builder.HasIndex(x => x.DiplomaId);

            

            builder.HasOne(x => x.Diploma)
                .WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.DiplomaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
