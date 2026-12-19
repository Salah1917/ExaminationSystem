using System;
using System.Threading;
using System.Threading.Tasks;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Diplomas;
using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Domain.Enums;
using MediatR;

namespace ExamSystem.Application.Features.Diplomas.Commands.PublishDiploma
{
    public record PublishDiplomaCommand(Guid Id) : IRequest<ApiResponse<DiplomaDto>>;

    public class PublishDiplomaCommandHandler : IRequestHandler<PublishDiplomaCommand, ApiResponse<DiplomaDto>>
    {
        private readonly IDiplomaRepository _diplomaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PublishDiplomaCommandHandler(IDiplomaRepository diplomaRepository, IUnitOfWork unitOfWork)
        {
            _diplomaRepository = diplomaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<DiplomaDto>> Handle(
            PublishDiplomaCommand request,
            CancellationToken cancellationToken)
        {
            var diploma = await _diplomaRepository.GetActiveByIdAsync(request.Id, cancellationToken);

            if (diploma == null)
            {
                return ResponseFactory.Failure<DiplomaDto>("404", "Diploma not found.");
            }

            if (diploma.DiplomaStatus == DiplomaStatus.Published)
            {
                return ResponseFactory.Failure<DiplomaDto>("409", "Diploma is already published.");
            }

            diploma.DiplomaStatus = DiplomaStatus.Published;
            diploma.UpdatedAt = DateTime.UtcNow;

            await _diplomaRepository.UpdateAsync(diploma);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var dto = new DiplomaDto
            {
                Id = diploma.Id,
                Title = diploma.Title,
                Description = diploma.Description,
                DiplomaStatus = diploma.DiplomaStatus,
                CreatedAt = diploma.CreatedAt,
                UpdatedAt = diploma.UpdatedAt
            };

            return ResponseFactory.Success(dto, "200", "Diploma published successfully.");
        }
    }
}
