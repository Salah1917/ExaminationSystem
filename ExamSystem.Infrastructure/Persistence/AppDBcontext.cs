using ExamSystem.Domain.Entities.Exams;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Infrastructure.Persistence;

public class AppDBcontext : DbContext
{
    public AppDBcontext(DbContextOptions<AppDBcontext> options) : base(options) { }

    DbSet<Exam> Exams { get; set; }
}
