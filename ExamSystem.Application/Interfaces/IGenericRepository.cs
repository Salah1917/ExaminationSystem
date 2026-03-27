namespace ExamSystem.Application.Interfaces;

public interface IGenericRepository<T>
{
        Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
}
