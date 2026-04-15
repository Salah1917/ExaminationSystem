using ExamSystem.Domain.Enums;

namespace ExamSystem.Application.DTOs.Diplomas
{
    public class DiplomaDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public DiplomaStatus DiplomaStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
