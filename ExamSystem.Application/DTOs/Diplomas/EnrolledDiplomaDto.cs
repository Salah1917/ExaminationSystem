namespace ExamSystem.Application.DTOs.Diplomas;

public class EnrolledDiplomaDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Progress { get; set; }
}
