using System;

namespace ExamSystem.API.ViewModels.Attempts;

public class GetStudentAttemptsVM
{
    public int? Page { get; set; } = 1;
    public int? PageSize { get; set; } = 20;
    public Guid? QuizId { get; set; }
    public Guid? DiplomaId { get; set; }
}
