using ExamSystem.Domain.Entities.Quizzes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Domain.Entities.Attempts
{
    public class AttemptAnswer
    {
        public int Id { get; set; }
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public int OrderIndex { get; set; } = 0;
        public Guid? SelectedOptionId { get; set; }
        public bool? IsCorrect { get; set; }
        public DateTime AnsweredAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public QuizAttempt Attempt { get; set; } = default!;
        public Question Question { get; set; } = default!;
        public Option? SelectedOption { get; set; }
    }
}
