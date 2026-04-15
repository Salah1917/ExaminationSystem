using ExamSystem.Application.Common.Caching;
using ExamSystem.Application.Common.Responses;
using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Caching;
using ExamSystem.Application.Interfaces.Diplomas;
using MediatR;


namespace ExamSystem.Application.Features.Diplomas.Commands
{
    public class DeleteDiplomaCommandHandler : IRequestHandler<DeleteDiplomaCommand, ApiResponse<string>>
    {
        private readonly IDiplomaRepository _diplomaRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICacheService _cacheService;

        public DeleteDiplomaCommandHandler(IDiplomaRepository diplomaRepository, IUnitOfWork unitOfWork, ICacheService cacheService)
        {
            _diplomaRepository = diplomaRepository;
            _unitOfWork = unitOfWork;
            _cacheService = cacheService;
        }
        public async Task<ApiResponse<string>> Handle(DeleteDiplomaCommand request, CancellationToken cancellationToken)
        {
            var diploma = await _diplomaRepository.GetActiveByIdAsync(request.id, cancellationToken);
            if (diploma == null)
                return ResponseFactory.Failure<string>
                    ("DIPLOMA_NOT_FOUND", "Diploma was not found." );

            var hasEnrollments = await _diplomaRepository.HasEnrollmentsAsync(request.id, cancellationToken);
            if(hasEnrollments)
                return ResponseFactory.Failure<string>
                    ("DIPLOMA_HAS_ENROLLMENTS", "Cannot delete diploma with active enrollments.");

            diploma.IsDeleted = true;
            diploma.DeletedAt = DateTime.UtcNow;
            diploma.UpdatedAt = DateTime.UtcNow;

            await _diplomaRepository.UpdateAsync(diploma);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _cacheService.Remove(CacheKeys.DiplomasAll);
            _cacheService.Remove(CacheKeys.DiplomaById(diploma.Id));

            return ResponseFactory.Success<string>("Diploma soft-deleted successfully", "DIPLOMA_DELETED", "Diploma deleted successfully.");
        }
    }
}
