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

namespace ExamSystem.Application.Features.Diplomas.Commands.UnpublishDiploma
{
    public record UnpublishDiplomaCommand(Guid Id) : IRequest<ApiResponse<DiplomaDto>>;

    public class UnpublishDiplomaCommandHandler : IRequestHandler<UnpublishDiplomaCommand, ApiResponse<DiplomaDto>>
    {
        private readonly IDiplomaRepository _diplomaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UnpublishDiplomaCommandHandler(IDiplomaRepository diplomaRepository, IUnitOfWork unitOfWork)
        {
            _diplomaRepository = diplomaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<DiplomaDto>> Handle(
            UnpublishDiplomaCommand request,
            CancellationToken cancellationToken)
        {
            var diploma = await _diplomaRepository.GetActiveByIdAsync(request.Id, cancellationToken);

            if (diploma == null)
            {
                return ResponseFactory.Failure<DiplomaDto>("404", "Diploma not found.");
            }

            if (diploma.DiplomaStatus != DiplomaStatus.Published)
            {
                return ResponseFactory.Failure<DiplomaDto>("409", "Diploma is not published.");
            }

            // Respect active-enrollment rules: cannot unpublish a diploma with active enrollments
            var hasActiveEnrollments = await _diplomaRepository.HasEnrollmentsAsync(request.Id, cancellationToken);
            if (hasActiveEnrollments)
            {
                return ResponseFactory.Failure<DiplomaDto>("409", "Cannot unpublish: diploma has active enrollments.");
            }

            diploma.DiplomaStatus = DiplomaStatus.Draft;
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

            return ResponseFactory.Success(dto, "200", "Diploma unpublished successfully.");
        }
    }
}
