using ExamSystem.Application.Common.Caching;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.DTOs.Diplomas;
using ExamSystem.Application.Interfaces.Caching;
using ExamSystem.Application.Interfaces.Diplomas;
using MediatR;

namespace ExamSystem.Application.Features.Diplomas.Query
{
    public class GetAllDiplomasQueryHandler : IRequestHandler<GetAllDiplomasQuery, ApiResponse<List<DiplomaDto>>>
    {
        private readonly IDiplomaRepository _diplomaRepository;
        private readonly ICacheService _cacheService;

        public GetAllDiplomasQueryHandler(IDiplomaRepository diplomaRepository,ICacheService cacheService)
        {
            _diplomaRepository = diplomaRepository;
            _cacheService = cacheService;
        }

        public async Task<ApiResponse<List<DiplomaDto>>> Handle(GetAllDiplomasQuery request, CancellationToken cancellationToken)
        {
            var diplomas = await _cacheService.GetOrCreateAsync(
                CacheKeys.DiplomasAll,
                async () =>
                {
                    var result = await _diplomaRepository.GetAllActiveAsync(cancellationToken);
                    return result.Select(d => new DiplomaDto
                    {
                        Id = d.Id,
                        Title = d.Title,
                        Description = d.Description,
                        DiplomaStatus = d.DiplomaStatus,
                        CreatedAt = d.CreatedAt,
                        UpdatedAt = d.UpdatedAt
                    }).ToList();
                },
                TimeSpan.FromMinutes(10),
                TimeSpan.FromMinutes(2)
                );

            return ResponseFactory.Success(diplomas ?? new List<DiplomaDto>(), "DIPLOMAS_FOUND", "Diplomas retrieved successfully.");
        }
    }
}
