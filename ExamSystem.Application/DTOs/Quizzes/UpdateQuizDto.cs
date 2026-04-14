using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.DTOs.Quizzes
{
    public class UpdateQuizDto
    {
        //Guid Id, string Title, int Duration, decimal? PassScore, int? MaxAttempts
        public Guid Id { get; set; }
        public string Title { get; set; }
        public int Duration { get; set; }
        public decimal? PassScore { get; set; }
        public int? MaxAttempts { get; set; }
    }
}
