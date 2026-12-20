using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Stats;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Caching;
using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Stats.Queries
{
    public record GetAdminAnalyticsQuery(
        DateTime? From,
        DateTime? To,
        Guid? DiplomaId) : IRequest<ApiResponse<AdminAnalyticsDto>>;

    public class GetAdminAnalyticsQueryHandler : IRequestHandler<GetAdminAnalyticsQuery, ApiResponse<AdminAnalyticsDto>>
    {
        private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;
        private readonly IGenericRepository<AttemptAnswer, int> _answerRepo;
        private readonly ICacheService _cache;

        public GetAdminAnalyticsQueryHandler(
            IGenericRepository<QuizAttempt, Guid> attemptRepo,
            IGenericRepository<AttemptAnswer, int> answerRepo,
            ICacheService cache)
        {
            _attemptRepo = attemptRepo;
            _answerRepo = answerRepo;
            _cache = cache;
        }

        public async Task<ApiResponse<AdminAnalyticsDto>> Handle(
            GetAdminAnalyticsQuery request,
            CancellationToken cancellationToken)
        {
            var cacheKey = $"admin:analytics:{request.From?.ToString("o") ?? "null"}:{request.To?.ToString("o") ?? "null"}:{request.DiplomaId?.ToString() ?? "null"}";

            var result = await _cache.GetOrCreateAsync(
                cacheKey,
                async () =>
                {
                    var dto = new AdminAnalyticsDto();

                    // Base attempt query: include quiz + diploma for cross-entity filters
                    var attemptsQuery = _attemptRepo.GetQueryable()
                        .Include(a => a.Quiz)
                            .ThenInclude(q => q.Diploma)
                        .Where(a => !a.IsDeleted && !a.Quiz.IsDeleted);

                    // Apply date range filter on StartTime (UTC)
                    if (request.From.HasValue)
                    {
                        attemptsQuery = attemptsQuery.Where(a => a.StartTime >= request.From.Value);
                    }
                    if (request.To.HasValue)
                    {
                        attemptsQuery = attemptsQuery.Where(a => a.StartTime <= request.To.Value);
                    }
                    // Apply diploma filter
                    if (request.DiplomaId.HasValue)
                    {
                        attemptsQuery = attemptsQuery.Where(a => a.Quiz.DiplomaId == request.DiplomaId.Value);
                    }

                    // --- pass_rate_by_quiz ---
                    var passRateByQuiz = await attemptsQuery
                        .Where(a =>
                            a.Status == AttemptStatus.Submitted ||
                            a.Status == AttemptStatus.Completed ||
                            a.Status == AttemptStatus.TimeOut)
                        .GroupBy(a => new { a.QuizId, a.Quiz.Title })
                        .Select(g => new PassRateByQuizDto
                        {
                            QuizId = g.Key.QuizId,
                            QuizTitle = g.Key.Title,
                            PassRate = Math.Round(
                                g.Count(a => a.Passed == true) / (decimal)g.Count() * 100m, 2)
                        })
                        .OrderByDescending(x => x.PassRate)
                        .ToListAsync(cancellationToken);

                    dto.PassRateByQuiz = passRateByQuiz;

                    // --- avg_score_by_diploma ---
                    var avgScoreByDiploma = await attemptsQuery
                        .Where(a => a.Score.HasValue)
                        .GroupBy(a => new { a.Quiz.DiplomaId, a.Quiz.Diploma.Title })
                        .Select(g => new AvgScoreByDiplomaDto
                        {
                            DiplomaId = g.Key.DiplomaId,
                            DiplomaTitle = g.Key.Title,
                            AvgScore = Math.Round(g.Average(a => a.Score!.Value), 2)
                        })
                        .OrderByDescending(x => x.AvgScore)
                        .ToListAsync(cancellationToken);

                    dto.AvgScoreByDiploma = avgScoreByDiploma;

                    // --- attempts_over_time ---
                    var attemptsOverTime = await attemptsQuery
                        .GroupBy(a => a.StartTime.Date)
                        .Select(g => new AttemptsOverTimeDto
                        {
                            Date = g.Key,
                            Attempts = g.Count()
                        })
                        .OrderBy(x => x.Date)
                        .ToListAsync(cancellationToken);

                    dto.AttemptsOverTime = attemptsOverTime;

                    // --- top_failed_questions (< 40% correct rate) ---
                    var answersQuery = _answerRepo.GetQueryable()
                        .Include(aa => aa.Question)
                            .ThenInclude(q => q.Quiz)
                        .Where(aa => !aa.IsDeleted && aa.IsCorrect.HasValue && !aa.Question.IsDeleted);

                    if (request.From.HasValue)
                    {
                        answersQuery = answersQuery.Where(aa => aa.AnsweredAt >= request.From.Value);
                    }
                    if (request.To.HasValue)
                    {
                        answersQuery = answersQuery.Where(aa => aa.AnsweredAt <= request.To.Value);
                    }
                    if (request.DiplomaId.HasValue)
                    {
                        answersQuery = answersQuery.Where(aa => aa.Question.Quiz.DiplomaId == request.DiplomaId.Value);
                    }

                    var topFailedQuestions = await answersQuery
                        .GroupBy(aa => new
                        {
                            aa.QuestionId,
                            aa.Question.Text,
                            aa.Question.QuizId,
                            QuizTitle = aa.Question.Quiz.Title
                        })
                        .Select(g => new TopFailedQuestionDto
                        {
                            QuestionId = g.Key.QuestionId,
                            QuestionText = g.Key.Text,
                            QuizId = g.Key.QuizId,
                            QuizTitle = g.Key.QuizTitle,
                            CorrectRate = Math.Round(
                                g.Count(aa => aa.IsCorrect == true) / (decimal)g.Count() * 100m, 2)
                        })
                        .Where(x => x.CorrectRate < 40m)
                        .OrderBy(x => x.CorrectRate)
                        .ToListAsync(cancellationToken);

                    dto.TopFailedQuestions = topFailedQuestions;

                    return ResponseFactory.Success(dto, "200", "Analytics retrieved.");
                },
                TimeSpan.FromMinutes(10));
            return result!;
        }
    }
}
