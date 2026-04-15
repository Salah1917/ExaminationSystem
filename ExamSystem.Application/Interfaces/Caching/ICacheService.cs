using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem.Application.Interfaces.Caching
{
    public interface ICacheService
    {
        Task<T?> GetOrCreateAsync<T>(string key,Func<Task<T>> factory,TimeSpan absoluteExpiration,TimeSpan? slidingExpiration = null);
        void Remove(string key);
    }
}
