using ExamSystem.Application.Common.Caching;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using ExamSystem.Application.Interfaces.Caching;
using ExamSystem.Application.Interfaces.Diplomas;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Features.Diplomas.Query
{
    public class GetDiplomaByIdQueryHandler : IRequestHandler<GetDiplomaByIdQuery, ApiResponse<DiplomaDto>>
    {
        private readonly IDiplomaRepository _diplomaRepository;
        private readonly ICacheService _cacheService;

        public GetDiplomaByIdQueryHandler(IDiplomaRepository diplomaRepository,ICacheService cacheService)
        {
            _diplomaRepository = diplomaRepository;
            _cacheService = cacheService;
        }

        public async Task<ApiResponse<DiplomaDto>> Handle(GetDiplomaByIdQuery request, CancellationToken cancellationToken)
        {
            var cacheKey = CacheKeys.DiplomaById(request.Id);
            var diplomaDto = await _cacheService.GetOrCreateAsync(
                cacheKey,
                async () =>
                {
                    var diploma = await _diplomaRepository.GetActiveByIdAsync(request.Id , cancellationToken);
                    if (diploma == null)
                        return null;
                    
                    return new DiplomaDto
                    {
                        Id = diploma.Id,
                        Title = diploma.Title,
                        Description = diploma.Description,
                        DiplomaStatus = diploma.DiplomaStatus,
                        CreatedAt = diploma.CreatedAt,
                        UpdatedAt = diploma.UpdatedAt
                    };
                },
                TimeSpan.FromMinutes(10),
                TimeSpan.FromMinutes(2)
            );

            if (diplomaDto == null)
                return ResponseFactory.Failure<DiplomaDto>
                    ("DIPLOMA_NOT_FOUND","Diploma was not found.");

            return ResponseFactory.Success(diplomaDto, "DIPLOMA_FOUND", "Diploma retrieved successfully.");
        }
    }
}
