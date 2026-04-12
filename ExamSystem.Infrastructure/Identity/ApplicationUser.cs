using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Domain.Entities.Users;
using ExamSystem.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace ExamSystem.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = default!;
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? LastName { get; set; }

    public AccountStatus AccountStatus { get; set; }
    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Relations
    public ICollection<Diploma> Diplomas { get; set; } = new List<Diploma>();
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    public ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

}
