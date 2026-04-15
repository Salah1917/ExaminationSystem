using ExamSystem.Application.Common.Caching;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Caching;
using ExamSystem.Application.Interfaces.Diplomas;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Diplomas.Commands
{
    public class UpdateDiplomaCommandHandler : IRequestHandler<UpdateDiplomaCommand, ApiResponse<DiplomaDto>>
    {
        private readonly IDiplomaRepository _diplomaRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cacheService;

        public UpdateDiplomaCommandHandler(IDiplomaRepository diplomaRepository, IUnitOfWork unitOfWork, ICacheService cacheService)
        {
            _diplomaRepository = diplomaRepository;
            _unitOfWork = unitOfWork;
            _cacheService = cacheService;
        }

        public async Task<ApiResponse<DiplomaDto>> Handle(UpdateDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diploma = await _diplomaRepository.GetActiveByIdAsync(request.id , cancellationToken);

            if (diploma == null)
                return ResponseFactory.Failure<DiplomaDto>
                    ("DIPLOMA_NOT_FOUND", "Diploma was not found.");

            var normalizedTitle = request.Title?.Trim();

            if (string.IsNullOrWhiteSpace(normalizedTitle))
                return ResponseFactory.Failure<DiplomaDto>
                    ("INVALID_TITLE", "Title cannot be empty.");

            var titleExist = await _diplomaRepository.ExistsAnotherByTitleAsync(normalizedTitle , request.id , cancellationToken);
            if (titleExist)
                return ResponseFactory.Failure<DiplomaDto>
                    ("DIPLOMA_TITLE_EXISTS","Another diploma with the same title already exists.");

            diploma.Title = normalizedTitle;
            diploma.Description = request.Description?.Trim();
            diploma.UpdatedAt = DateTime.UtcNow;
            
            await _diplomaRepository.UpdateAsync(diploma);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _cacheService.Remove(CacheKeys.DiplomasAll);
            _cacheService.Remove(CacheKeys.DiplomaById(diploma.Id));

            var diplomaDto = new DiplomaDto
            {
                Id = diploma.Id,
                Title = diploma.Title,
                Description = diploma.Description,
                DiplomaStatus = diploma.DiplomaStatus,
                CreatedAt = diploma.CreatedAt,
                UpdatedAt = diploma.UpdatedAt
            };

            return ResponseFactory.Success(diplomaDto, "DIPLOMA_UPDATED",  "Diploma updated successfully.");
        }
    }
}
