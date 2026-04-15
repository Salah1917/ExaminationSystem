namespace ExamSystem.Application.Interfaces;

public interface IGenericRepository<T , TData> where T : class
{
    Task<T?> GetByIdAsync(TData id);
    Task<List<T>> GetAllAsync();
    IQueryable<T> GetQueryable();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(TData id);
}
