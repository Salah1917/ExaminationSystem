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

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await ApplyAttemptTimingDefaultsAsync(cancellationToken);
        return await base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplyAttemptTimingDefaultsAsync(CancellationToken.None).GetAwaiter().GetResult();
        return base.SaveChanges();
    }

    private async Task ApplyAttemptTimingDefaultsAsync(CancellationToken cancellationToken)
    {
        var addedAttempts = ChangeTracker
            .Entries<QuizAttempt>()
            .Where(e => e.State == EntityState.Added)
            .Select(e => e.Entity)
            .ToList();

        if (addedAttempts.Count == 0)
        {
            return;
        }

        foreach (var attempt in addedAttempts)
        {
            if (attempt.StartTime == default)
            {
                attempt.StartTime = DateTime.UtcNow;
            }

            if (attempt.Deadline != default && attempt.Deadline > attempt.StartTime)
            {
                continue;
            }

            var durationMinutes = await Quizzes
                .AsNoTracking()
                .Where(q => q.Id == attempt.QuizId && !q.IsDeleted)
                .Select(q => (int?)q.DurationMinutes)
                .FirstOrDefaultAsync(cancellationToken);

            if (durationMinutes.HasValue && durationMinutes.Value > 0)
            {
                attempt.Deadline = attempt.StartTime.AddMinutes(durationMinutes.Value);
            }
        }
    }


}
