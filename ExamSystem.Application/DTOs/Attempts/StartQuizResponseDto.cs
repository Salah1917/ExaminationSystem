using System;
using System.Collections.Generic;

namespace ExamSystem.Application.DTOs.Attempts
{
    public class StartQuizResponseDto
    {
        public Guid AttemptId { get; set; }
        public DateTime Deadline { get; set; }
        public List<StartQuizQuestionDto> Questions { get; set; } = new();
    }

    public class StartQuizQuestionDto
    {
        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        public List<StartQuizOptionDto> Options { get; set; } = new();
    }

    public class StartQuizOptionDto
    {
        public Guid OptionId { get; set; }
        public string Text { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
    }
}
