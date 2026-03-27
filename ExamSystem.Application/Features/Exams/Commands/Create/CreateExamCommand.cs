using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces.Exams;
using ExamSystem.Domain.Entities.Exams;
using MediatR;

namespace ExamSystem.Application.Features.Exams.Commands.Create;

public record CreateExamCommand(string Title) : IRequest<ApiResponse<Guid>>;

public class CreateExamCommandHandler : IRequestHandler<CreateExamCommand, ApiResponse<Guid>>
{
    private readonly IExamRepository _examRepo;
    public CreateExamCommandHandler(IExamRepository examRepo)
    {
        _examRepo = examRepo;
    }
    public async Task<ApiResponse<Guid>> Handle(CreateExamCommand request, CancellationToken cancellationToken)
    {
        var exam = new Exam
        {
            Title = request.Title,
        };
        await _examRepo.AddAsync(exam);
        return ResponseFactory.Success(exam.Id, "Createda_Success");
    }
}