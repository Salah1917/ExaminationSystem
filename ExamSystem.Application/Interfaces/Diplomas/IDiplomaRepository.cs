using ExamSystem.Domain.Entities.Diplomas;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Application.Interfaces.Diplomas
{
    public interface IDiplomaRepository : IGenericRepository<Diploma, Guid>
    {
        Task<Diploma?> GetActiveByIdAsync(Guid id , CancellationToken cancellationToken = default);
        Task<List<Diploma>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsByTitleAsync(string title, CancellationToken cancellationToken = default);
        Task<bool> HasEnrollmentsAsync(Guid diplomaId, CancellationToken cancellationToken = default);
        Task<bool> ExistsAnotherByTitleAsync(string title, Guid id, CancellationToken cancellationToken = default);

    }
}
