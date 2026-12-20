using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Quizzes;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Quizzes.Queries
{
    public record GetQuizValidationQuery(Guid QuizId) : IRequest<ApiResponse<QuizValidationResultDto>>;

    public class GetQuizValidationQueryHandler : IRequestHandler<GetQuizValidationQuery, ApiResponse<QuizValidationResultDto>>
    {
        private readonly IGenericRepository<Quiz, Guid> _quizRepo;

        public GetQuizValidationQueryHandler(IGenericRepository<Quiz, Guid> quizRepo)
        {
            _quizRepo = quizRepo;
        }

        public async Task<ApiResponse<QuizValidationResultDto>> Handle(
            GetQuizValidationQuery request,
            CancellationToken cancellationToken)
        {
            var quiz = await _quizRepo.GetQueryable()
                .Include(q => q.Questions)
                    .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == request.QuizId && !q.IsDeleted, cancellationToken);

            if (quiz == null)
            {
                return ResponseFactory.Failure<QuizValidationResultDto>("404", "Quiz not found.");
            }

            var checks = new List<QuizValidationCheckDto>();
            var questions = quiz.Questions.Where(q => !q.IsDeleted).ToList();

            // Check 1: At least one question
            var hasQuestions = questions.Count > 0;
            checks.Add(new QuizValidationCheckDto
            {
                Name = "Has at least one question",
                Passed = hasQuestions,
                Message = hasQuestions
                    ? $"Quiz has {questions.Count} question(s)."
                    : "Quiz has no questions. Add at least one question before publishing."
            });

            // Check 2: Duration > 0
            var validDuration = quiz.DurationMinutes > 0;
            checks.Add(new QuizValidationCheckDto
            {
                Name = "Valid duration",
                Passed = validDuration,
                Message = validDuration
                    ? $"Duration is {quiz.DurationMinutes} minute(s)."
                    : "Duration must be greater than 0."
            });

            // Check 3: Pass score 0-100
            var validPassScore = quiz.PassScore >= 0m && quiz.PassScore <= 100m;
            checks.Add(new QuizValidationCheckDto
            {
                Name = "Valid pass score (0-100)",
                Passed = validPassScore,
                Message = validPassScore
                    ? $"Pass score is {quiz.PassScore}."
                    : "Pass score must be between 0 and 100."
            });

            // Check 4 & 5: Each question has >= 2 options and exactly 1 IsCorrect
            foreach (var question in questions)
            {
                var options = question.Options.Where(o => !o.IsDeleted).ToList();
                var optionCount = options.Count;
                var correctCount = options.Count(o => o.IsCorrect);

                checks.Add(new QuizValidationCheckDto
                {
                    Name = $"Question '{question.Text}' has at least 2 options",
                    Passed = optionCount >= 2,
                    Message = optionCount >= 2
                        ? $"Has {optionCount} option(s)."
                        : $"Has {optionCount} option(s), needs at least 2."
                });

                checks.Add(new QuizValidationCheckDto
                {
                    Name = $"Question '{question.Text}' has exactly 1 correct answer",
                    Passed = correctCount == 1,
                    Message = correctCount == 1
                        ? "Has 1 correct option."
                        : correctCount == 0
                            ? "Has no correct option. Mark exactly one option as correct."
                            : $"Has {correctCount} correct options. Keep exactly one."
                });
            }

            var isValid = checks.All(c => c.Passed);
            return ResponseFactory.Success(
                new QuizValidationResultDto { IsValid = isValid, Checks = checks },
                "200",
                isValid ? "Quiz is valid for publishing." : "Quiz is not valid for publishing.");
        }
    }
}
