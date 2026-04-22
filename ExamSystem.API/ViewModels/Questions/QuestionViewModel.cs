using System;
using System.Collections.Generic;

namespace ExamSystem.API.ViewModels.Questions
{
    public class QuestionViewModel
    {
        public Guid Id { get; set; }
        public Guid QuizId { get; set; }
        public string Text { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public int OrderIndex { get; set; }
        public List<OptionViewModel> Options { get; set; } = new List<OptionViewModel>();
    }
}
