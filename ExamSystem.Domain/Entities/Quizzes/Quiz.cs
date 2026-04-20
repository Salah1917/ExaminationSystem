using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Domain.Entities.Quizzes
{
    public class Quiz
    {
        public Guid Id { get; set; }

        public Guid DiplomaId { get; set; }

        public string Title { get; set; } = default!;
        public string? Instructions { get; set; }
        public int DurationMinutes { get; set; }
        public decimal PassScore { get; set; } = 60m;
        public int? MaxAttempts { get; set; }

        public QuizStatus Status { get; set; }

        public DateTime? PublishedAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public Diploma Diploma { get; set; } = default!;
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    }
}
