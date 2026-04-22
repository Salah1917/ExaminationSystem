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

public class GetAdminAttemptsQuery : IRequest<PagedResponse<List<AttemptListItemDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? QuizId { get; set; }
    public Guid? StudentId { get; set; }
    public string? SortBy { get; set; }
    public string? SortDir { get; set; }
}

public class GetAdminAttemptsQueryHandler : IRequestHandler<GetAdminAttemptsQuery, PagedResponse<List<AttemptListItemDto>>>
{
    private const int MaxPageSize = 50;
    private readonly IGenericRepository<QuizAttempt, Guid> _attemptRepo;

    public GetAdminAttemptsQueryHandler(IGenericRepository<QuizAttempt, Guid> attemptRepo)
    {
        _attemptRepo = attemptRepo;
    }

    public async Task<PagedResponse<List<AttemptListItemDto>>> Handle(GetAdminAttemptsQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 20 : request.PageSize;
        pageSize = pageSize > MaxPageSize ? MaxPageSize : pageSize;

        var query = _attemptRepo.GetQueryable()
            .Where(a => !a.IsDeleted);

        if (request.QuizId.HasValue)
        {
            query = query.Where(a => a.QuizId == request.QuizId.Value);
        }

        if (request.StudentId.HasValue)
        {
            query = query.Where(a => a.StudentId == request.StudentId.Value);
        }

        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        var sortDir = request.SortDir?.Trim().ToLowerInvariant();
        var isAsc = sortDir == "asc";

        query = sortBy switch
        {
            "score" => isAsc
                ? query.OrderBy(a => a.Score ?? decimal.MinValue).ThenBy(a => a.Id)
                : query.OrderByDescending(a => a.Score ?? decimal.MinValue).ThenBy(a => a.Id),
            "created_at" or "createdat" => isAsc
                ? query.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)
                : query.OrderByDescending(a => a.CreatedAt).ThenBy(a => a.Id),
            _ => query.OrderByDescending(a => a.CreatedAt).ThenBy(a => a.Id)
        };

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

        return PagedResponseFactory.Create(data, "ATTEMPTS_FOUND", page, pageSize, totalCount);
    }
}
