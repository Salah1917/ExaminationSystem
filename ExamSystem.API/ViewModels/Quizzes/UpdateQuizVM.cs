using System.Text.Json.Serialization;

namespace ExamSystem.API.ViewModels.Quizzes
{
    public class UpdateQuizVM
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = default!;

        [JsonPropertyName("duration")]
        public int Duration { get; set; }

        [JsonPropertyName("pass_score")]
        public decimal? PassScore { get; set; }

        [JsonPropertyName("max_attempts")]
        public int? MaxAttempts { get; set; }
    }
}
