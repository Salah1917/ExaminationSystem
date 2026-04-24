using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Attempts;
using ExamSystem.Application.Interfaces;
using ExamSystem.Domain.Entities.Attempts;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Attempts.Queries;

public class GetStudentAttemptsQuery : IRequest<PagedResponse<List<AttemptListItemDto>>>
{
    public Guid UserId { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? QuizId { get; set; }
    public Guid? DiplomaId { get; set; }
}

public class GetStudentAttemptsQueryHandler : IRequestHandler<GetStudentAttemptsQuery, PagedResponse<List<AttemptListItemDto>>>
{
    private const int MaxPageSize = 50;
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;

    public GetStudentAttemptsQueryHandler(IGenericRepository<QuizAttempt, Guid> attemptRepo)
    {
        _attemptRepo = attemptRepo;
    }

    public async Task<PagedResponse<List<AttemptListItemDto>>> Handle(GetStudentAttemptsQuery request, CancellationToken cancellationToken)
    {
        //var page = request.Page < 1 ? 1 : request.Page;
        //var pageSize = request.PageSize < 1 ? 20 : request.PageSize;
        var page = Math.Max(request.Page, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, MaxPageSize);
        pageSize = pageSize > MaxPageSize ? MaxPageSize : pageSize;

        var query = _attemptRepo.GetQueryable()
            .AsNoTracking()
            .Where(a => !a.IsDeleted && a.Student.UserId == request.UserId);

        if (request.QuizId.HasValue)
        {
            query = query.Where(a => a.QuizId == request.QuizId.Value);
        }

        if (request.DiplomaId.HasValue)
        {
            query = query.Where(a => a.Quiz.DiplomaId == request.DiplomaId.Value);
        }

        query = query.OrderByDescending(a => a.CreatedAt).ThenBy(a => a.Id);

        var totalCount = await query.CountAsync(cancellationToken);

        var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AttemptListItemDto
            {
                AttemptId = a.Id,
                StudentId = a.StudentId,
                QuizId = a.QuizId,
                Score = a.Score,
                Status = a.Status,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return PagedResponseFactory.Create(data, "STUDENT_ATTEMPTS_FOUND", page, pageSize, totalCount);
    }
}
