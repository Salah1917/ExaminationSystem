using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Entities.Diplomas;

namespace ExamSystem.Domain.Entities.Students;

public class Student 
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
}
