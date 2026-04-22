using System;

namespace ExamSystem.API.ViewModels.Questions
{
    public class OptionViewModel
    {
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
