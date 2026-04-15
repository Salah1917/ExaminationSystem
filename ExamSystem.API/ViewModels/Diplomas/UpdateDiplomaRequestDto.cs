namespace ExamSystem.API.ViewModels.Diplomas
{
    public class UpdateDiplomaRequestDto
    {
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
    }
}
