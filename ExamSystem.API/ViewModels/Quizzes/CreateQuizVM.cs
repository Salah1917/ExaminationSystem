using System.Text.Json.Serialization;

namespace ExamSystem.API.ViewModels.Quizzes
{
    public class CreateQuizVM
    {
        //[JsonPropertyName("title")]
        //public string Title { get; set; } = default!;

        //[JsonPropertyName("duration")]
        //public int Duration { get; set; }

        //[JsonPropertyName("pass_score")]
        //public decimal? PassScore { get; set; }

        //[JsonPropertyName("max_attempts")]
        //public int? MaxAttempts { get; set; }
        public Guid DiplomaId { get; set; }
        public string Title { get; set; } = default!;
        public int DurationMinutes { get; set; }
        public decimal? PassScore { get; set; }
        public int? MaxAttempts { get; set; }
    }
}
