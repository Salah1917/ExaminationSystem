using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using ExamSystem.Application.Interfaces.Auth;
using ExamSystem.Application.Interfaces.Diplomas;
using ExamSystem.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Features.Diplomas.Query;

public class GetDiplomasQueryHandler : IRequestHandler<GetDiplomasQuery, PagedResponse<List<EnrolledDiplomaDto>>>
{
    private const int MaxPageSize = 50;
    private readonly IDiplomaRepository _diplomaRepository;
    private readonly IUserContext _userContext;

    public GetDiplomasQueryHandler(IDiplomaRepository diplomaRepository, IUserContext userContext)
    {
        _diplomaRepository = diplomaRepository;
        _userContext = userContext;
    }

    public async Task<PagedResponse<List<EnrolledDiplomaDto>>> Handle(GetDiplomasQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page < 1 ? 1 : request.Page;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;
        pageSize = pageSize > MaxPageSize ? MaxPageSize : pageSize;

        var userId = _userContext.UserId;

        var query = _diplomaRepository.GetQueryable()
            .Where(d => !d.IsDeleted && d.DiplomaStatus == DiplomaStatus.Published)
            .Where(d => d.Enrollments.Any(e => e.StudentId == userId && !e.IsDeleted));

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = $"%{request.Search.Trim()}%";
            query = query.Where(d =>
                EF.Functions.Like(d.Title, pattern) ||
                EF.Functions.Like(d.Description ?? string.Empty, pattern));
        }

        var sortBy = request.SortBy?.Trim().ToLowerInvariant();
        var sortDir = request.SortDir?.Trim().ToLowerInvariant();
        var isAsc = sortDir == "asc";

        query = sortBy switch
        {
            "title" => isAsc
                ? query.OrderBy(d => d.Title).ThenBy(d => d.Id)
                : query.OrderByDescending(d => d.Title).ThenBy(d => d.Id),
            "createdat" => isAsc
                ? query.OrderBy(d => d.CreatedAt).ThenBy(d => d.Id)
                : query.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id),
            _ => query.OrderByDescending(d => d.CreatedAt).ThenBy(d => d.Id)
        };

        var totalCount = await query.CountAsync(cancellationToken);

        var data = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(d => new EnrolledDiplomaDto
            {
                Id = d.Id,
                Title = d.Title,
                Progress = d.Enrollments
                    .Where(e => e.StudentId == userId && !e.IsDeleted)
                    .Select(e => e.Progress)
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return PagedResponseFactory.Create(data, "DIPLOMAS_FOUND", page, pageSize, totalCount);
    }
}
