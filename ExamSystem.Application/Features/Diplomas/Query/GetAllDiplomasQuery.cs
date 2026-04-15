using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using MediatR;


namespace ExamSystem.Application.Features.Diplomas.Query
{
    public record GetAllDiplomasQuery() : IRequest<ApiResponse<List<DiplomaDto>>>;

}
