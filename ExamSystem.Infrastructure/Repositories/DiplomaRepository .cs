using ExamSystem.Application.Interfaces;
using ExamSystem.Application.Interfaces.Diplomas;
using ExamSystem.Domain.Entities.Diplomas;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Infrastructure.Repositories
{
    public class DiplomaRepository : GenericRepository<Diploma , Guid> , IDiplomaRepository
    {
        public DiplomaRepository(AppDBcontext context) : base(context)
        {
        }

        public Task<Diploma?> GetActiveByIdAsync(Guid id , CancellationToken cancellationToken = default)
        {
            return _context.Diplomas.FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, cancellationToken);
        }

        public async Task<List<Diploma>> GetAllActiveAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Diplomas
                .AsNoTracking()
                .Where(d => !d.IsDeleted)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsByTitleAsync(string title , CancellationToken cancellationToken = default)
        {
            return await _context.Diplomas
                .AnyAsync(d => !d.IsDeleted && d.Title.ToLower() == title.ToLower(), cancellationToken);
        }

        public async Task<bool> ExistsAnotherByTitleAsync(string title, Guid excludedId, CancellationToken cancellationToken = default)
        {
            return await _context.Diplomas
                .AnyAsync(d => d.Id != excludedId && !d.IsDeleted && d.Title.ToLower() == title.ToLower(), cancellationToken);
        }

        public async Task<bool> HasEnrollmentsAsync(Guid diplomaId , CancellationToken cancellationToken = default)
        {
            return await _context.Set<Enrollment>()
                .AnyAsync(e => e.DiplomaId == diplomaId && !e.IsDeleted, cancellationToken);
        }
    }
}
