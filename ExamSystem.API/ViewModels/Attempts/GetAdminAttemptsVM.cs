using System;
using Microsoft.AspNetCore.Mvc;

namespace ExamSystem.API.ViewModels.Attempts;

public class GetAdminAttemptsVM
{
    [FromQuery(Name = "page")]
    public int? Page { get; set; }

    [FromQuery(Name = "per_page")]
    public int? PerPage { get; set; }

    [FromQuery(Name = "quiz_id")]
    public Guid? QuizId { get; set; }

    [FromQuery(Name = "student_id")]
    public Guid? StudentId { get; set; }

    [FromQuery(Name = "sort_by")]
    public string? SortBy { get; set; }

    [FromQuery(Name = "sort_dir")]
    public string? SortDir { get; set; }
}
