using System;
using System.Collections.Generic;

namespace ExamSystem.Application.DTOs.Questions
{
    public class CreateQuestionDto
    {
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public int OrderIndex { get; set; } = 1;
        public List<CreateOptionDto> Options { get; set; } = new List<CreateOptionDto>();
    }
}
