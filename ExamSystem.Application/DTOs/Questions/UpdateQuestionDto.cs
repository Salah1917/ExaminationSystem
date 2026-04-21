using System;
using System.Collections.Generic;

namespace ExamSystem.Application.DTOs.Questions
{
    public class UpdateQuestionDto
    {
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public int OrderIndex { get; set; }
        public List<UpdateOptionDto> Options { get; set; } = new List<UpdateOptionDto>();
    }
}
