using System.Collections.Generic;

namespace ExamSystem.Application.DTOs.Quizzes
{
    public class QuizValidationResultDto
    {
        public bool IsValid { get; set; }
        public List<QuizValidationCheckDto> Checks { get; set; } = new();
    }

    public class QuizValidationCheckDto
    {
        public string Name { get; set; } = string.Empty;
        public bool Passed { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
