using ExamSystem.Application.Interfaces;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore.Storage;

namespace ExamSystem.Infrastructure.Persistence.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDBcontext _context;
    private IDbContextTransaction? _transaction;
    public UnitOfWork(AppDBcontext context )
    {
        _context = context;
    }
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
       return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _context.SaveChangesAsync(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
       if (_transaction != null)
        {
            return _transaction.RollbackAsync(cancellationToken);
        }
        return Task.CompletedTask;
    }
}
