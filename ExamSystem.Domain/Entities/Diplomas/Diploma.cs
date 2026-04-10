using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;

namespace ExamSystem.Domain.Entities.Diplomas
{
    public class Diploma
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DiplomaStatus DiplomaStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();

    }
}
