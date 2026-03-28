using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Features.Exams.DTOs;
using ExamSystem.Application.Interfaces.Exams;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace ExamSystem.Application.Features.Exams.Query.GetExams;

public class GetExamsQuery : IRequest<PagedResponse<List<ExamDTO>>>
{
    public GetExamsQuery(int _pageNumber , int _pageSize)
    {
        PageNumber = _pageNumber;
        PageSize = _pageSize;
    }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}

public class GetExamsHandler : IRequestHandler<GetExamsQuery, PagedResponse<List<ExamDTO>>>
{
    private readonly IExamRepository _examRepo;
    public GetExamsHandler(IExamRepository examRepository)
    {
        _examRepo = examRepository;
    }

    public async Task<PagedResponse<List<ExamDTO>>> Handle(GetExamsQuery request, CancellationToken cancellationToken)
    {
        var query = _examRepo.GetQueryable();

        var totalCount = await query.CountAsync();

        var res = await query.Skip((request.PageNumber - 1 )* request.PageSize)
            .Take(request.PageSize)
            .Select(ex => new ExamDTO
            {
                Title = ex.Title,
            }).ToListAsync();

        return PagedResponseFactory.Create(res, "Returned", request.PageSize, request.PageNumber, totalCount);
    }
}