using System;

namespace ExamSystem.Application.DTOs.Questions
{
    public class UpdateOptionDto
    {
        public Guid? Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
    }
}
