using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Domain.Entities.Exams;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Entities.Students;
using ExamSystem.Domain.Entities.Users;
using ExamSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Infrastructure.Persistence.Context;

public class AppDBcontext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDBcontext(DbContextOptions<AppDBcontext> options) : base(options) { }

    public DbSet<Exam> Exams { get; set; }
    public DbSet<OtpCode> OtpCodes { get; set; }
    public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Diploma> Diplomas { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
    public DbSet<Quiz> Quizzes { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<Option> Options { get; set; }
    public DbSet<QuizAttempt> QuizAttempts { get; set; }
    public DbSet<AttemptAnswer> AttemptAnswers { get; set; }
    public DbSet<AttemptResult> AttemptResults { get; set; }
    public DbSet<Student> Students { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AppDBcontext).Assembly);
    }


}
