using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Entities.Students;
using ExamSystem.Domain.Entities.Users;
using ExamSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Domain.Entities.Attempts
{
    public class QuizAttempt
    {
        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Student Student { get; set; } = default!;
        public Guid QuizId { get; set; }
        public Quiz Quiz { get; set; } = default!;

        public AttemptStatus Status { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public decimal? Score { get; set; }
        public bool? Passed { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;


        public ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new List<AttemptAnswer>();
    }
}
