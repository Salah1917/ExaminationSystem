using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Caching;
using ExamSystem.Application.Interfaces.Diplomas;
using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Diplomas.Commands
{
    public class CreateDiplomaCommandHandler : IRequestHandler<CreateDiplomaCommand, ApiResponse<DiplomaDto>>
    {
        private readonly IDiplomaRepository _diplomaRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cacheService;

        public CreateDiplomaCommandHandler(IDiplomaRepository diplomaRepository, IUnitOfWork unitOfWork, ICacheService cacheService)
        {
            _diplomaRepository = diplomaRepository;
            _unitOfWork = unitOfWork;
            _cacheService = cacheService;
        }
        public async Task<ApiResponse<DiplomaDto>> Handle(CreateDiplomaCommand request, CancellationToken cancellationToken)
        {
            var normalizedTitle = request.Title.Trim();

            if (string.IsNullOrWhiteSpace(normalizedTitle))
            {
                return ResponseFactory.Failure<DiplomaDto>(
                    "INVALID_TITLE",
                    "Title is required.");
            }

            var exists = await _diplomaRepository.ExistsByTitleAsync(normalizedTitle, cancellationToken);
            if (exists)
            {
                return ResponseFactory.Failure<DiplomaDto>(
                    "DIPLOMA_TITLE_EXISTS",
                    "A diploma with the same title already exists.");
            }

            var diploma = new Diploma
            {
                Id = Guid.NewGuid(),
                Title = normalizedTitle,
                Description = request.Description?.Trim(),
                DiplomaStatus = DiplomaStatus.Draft,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            await _diplomaRepository.AddAsync(diploma);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var diplomaDto = new DiplomaDto
            {
                Id = diploma.Id,
                Title = diploma.Title,
                Description = diploma.Description,
                DiplomaStatus = diploma.DiplomaStatus,
                CreatedAt = diploma.CreatedAt,
                UpdatedAt = diploma.UpdatedAt
            };

            return ResponseFactory.Success(diplomaDto, "DIPLOMA_CREATED" , "Diploma created successfully.");
        }
    }
}
