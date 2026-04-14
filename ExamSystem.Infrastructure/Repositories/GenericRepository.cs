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
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        if (entity == null)
            return;
        var prop = entity.GetType().GetProperty("IsDeleted");
        if (prop != null)
        {
            prop.SetValue(entity, true);
            _context.Set<T>().Update(entity);
        }
        else
        {
            _context.Set<T>().Remove(entity);
        }
        await _context.SaveChangesAsync();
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

    public async Task UpdateAsync(T entity)
    {
        _context.Set<T>().Update(entity);
        await _context.SaveChangesAsync();
    }
}
