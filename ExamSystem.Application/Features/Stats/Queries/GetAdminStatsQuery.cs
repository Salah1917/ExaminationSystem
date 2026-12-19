using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Stats;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Caching;
using ExamSystem.Domain.Entities.Attempts;
using ExamSystem.Domain.Entities.Quizzes;
using ExamSystem.Domain.Entities.Students;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Stats.Queries
{
    public record GetAdminStatsQuery : IRequest<ApiResponse<AdminStatsDto>>;

    public class GetAdminStatsQueryHandler : IRequestHandler<GetAdminStatsQuery, ApiResponse<AdminStatsDto>>
    {
        private readonly IGenericRepository<Student, Guid> _studentRepo;
        private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;
        private readonly IGenericRepository<Quiz, Guid> _quizRepo;
        private readonly ICacheService _cache;

        public GetAdminStatsQueryHandler(
            IGenericRepository<Student, Guid> studentRepo,
            IGenericRepository<QuizAttempt, Guid> attemptRepo,
            IGenericRepository<Quiz, Guid> quizRepo,
            ICacheService cache)
        {
            _studentRepo = studentRepo;
            _attemptRepo = attemptRepo;
            _quizRepo = quizRepo;
            _cache = cache;
        }

        public async Task<ApiResponse<AdminStatsDto>> Handle(
            GetAdminStatsQuery request,
            CancellationToken cancellationToken)
        {
            var result = await _cache.GetOrCreateAsync(
                "admin:stats",
                async () =>
                {
                    var today = DateTime.UtcNow.Date;

                    var totalUsers = await _studentRepo.GetQueryable().CountAsync(cancellationToken);

                    var activeUsersToday = await _attemptRepo.GetQueryable()
                        .Where(a => !a.IsDeleted && a.StartTime.Date == today)
                        .Select(a => a.StudentId)
                        .Distinct()
                        .CountAsync(cancellationToken);

                    var totalQuizzes = await _quizRepo.GetQueryable()
                        .CountAsync(q => !q.IsDeleted, cancellationToken);

                    var totalAttempts = await _attemptRepo.GetQueryable()
                        .CountAsync(a => !a.IsDeleted, cancellationToken);

                    var terminalAttempts = await _attemptRepo.GetQueryable()
                        .Where(a =>
                            !a.IsDeleted &&
                            (a.Status == AttemptStatus.Submitted ||
                             a.Status == AttemptStatus.Completed ||
                             a.Status == AttemptStatus.TimeOut))
                        .ToListAsync(cancellationToken);

                    var passedCount = terminalAttempts.Count(a => a.Passed == true);
                    var avgPassRate = terminalAttempts.Count > 0
                        ? (decimal)passedCount / terminalAttempts.Count * 100m
                        : 0m;

                    var dto = new AdminStatsDto
                    {
                        TotalUsers = totalUsers,
                        ActiveUsersToday = activeUsersToday,
                        TotalQuizzes = totalQuizzes,
                        TotalAttempts = totalAttempts,
                        AvgPassRate = Math.Round(avgPassRate, 2)
                    };

                    return ResponseFactory.Success(dto, "200", "Stats retrieved.");
                },
                TimeSpan.FromMinutes(5));
            return result!;
        }
    }
}
