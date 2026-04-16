using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using MediatR;

namespace ExamSystem.Application.Features.Diplomas.Query;

public class GetDiplomasQuery : IRequest<PagedResponse<List<EnrolledDiplomaDto>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public string? SortDir { get; set; }
}
