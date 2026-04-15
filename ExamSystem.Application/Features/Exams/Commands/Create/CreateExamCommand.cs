using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Exams;
using ExamSystem.Domain.Entities.Exams;
using MediatR;

namespace ExamSystem.Application.Features.Exams.Commands.Create;

public record CreateExamCommand(string Title) : IRequest<ApiResponse<Guid>>;

public class CreateExamCommandHandler : IRequestHandler<CreateExamCommand, ApiResponse<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGenericRepository<Exam , Guid> _examRepo;
    public CreateExamCommandHandler(IExamRepository examRepo , IUnitOfWork unitOfWork)
    {
        _examRepo = examRepo;
        _unitOfWork = unitOfWork;
    }
    public async Task<ApiResponse<Guid>> Handle(CreateExamCommand request, CancellationToken cancellationToken)
    {
        var exam = new Exam
        {
            Title = request.Title,
        };
        await _examRepo.AddAsync(exam);
        await _unitOfWork.SaveChangesAsync();
        return ResponseFactory.Success(exam.Id, "Createda_Success");
    }
}