using System.Collections.Generic;

namespace ExamSystem.Application.DTOs.Stats
{
    public class AdminAnalyticsDto
    {
        public List<PassRateByQuizDto> PassRateByQuiz { get; set; } = new();
        public List<AvgScoreByDiplomaDto> AvgScoreByDiploma { get; set; } = new();
        public List<AttemptsOverTimeDto> AttemptsOverTime { get; set; } = new();
        public List<TopFailedQuestionDto> TopFailedQuestions { get; set; } = new();
    }

    public class PassRateByQuizDto
    {
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public decimal PassRate { get; set; }
    }

    public class AvgScoreByDiplomaDto
    {
        public Guid DiplomaId { get; set; }
        public string DiplomaTitle { get; set; } = string.Empty;
        public decimal AvgScore { get; set; }
    }

    public class AttemptsOverTimeDto
    {
        public DateTime Date { get; set; }
        public int Attempts { get; set; }
    }

    public class TopFailedQuestionDto
    {
        public Guid QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public Guid QuizId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public decimal CorrectRate { get; set; }
    }
}
