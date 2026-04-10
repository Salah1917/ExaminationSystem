using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Persistence.Configurations.Diplomas
{
    public class DiplomaConfiguration : IEntityTypeConfiguration<Diploma>
    {
        public void Configure(EntityTypeBuilder<Diploma> builder)
        {

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .ValueGeneratedNever();

            builder.Property(x => x.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Description)
                .HasMaxLength(1000);

            builder.Property(x => x.DiplomaStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired();

            builder.Property(x => x.DeletedAt)
                .IsRequired(false);

            builder.Property(x => x.IsDeleted)
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasIndex(x => new { x.DiplomaStatus, x.IsDeleted });

            builder.HasIndex(x => x.Title)
                .HasFilter("[IsDeleted] = 0");

            builder.HasMany(x => x.Enrollments)
                .WithOne(x => x.Diploma)
                .HasForeignKey(x => x.DiplomaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(x => x.Quizzes)
                .WithOne(x => x.Diploma)
                .HasForeignKey(x => x.DiplomaId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
