using ExamSystem.Application.Interfaces;
using ExamSystem.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ExamSystem.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDBcontext _context;
    public GenericRepository(AppDBcontext context)
    {
        _context = context;
    }

    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        await _context.SaveChangesAsync();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<T>> GetAllAsync()
    {
       return await _context.Set<T>().AsNoTracking().ToListAsync();
    }
    public IQueryable<T> GetQueryable()
    {
        return _context.Set<T>().AsNoTracking().AsQueryable();
    }
    public Task<T> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task UpdateAsync(T entity)
    {
        throw new NotImplementedException();
    }
}
