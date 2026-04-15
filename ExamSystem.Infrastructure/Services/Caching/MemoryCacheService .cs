using ExamSystem.Application.Interfaces.Caching;
using Microsoft.Extensions.Caching.Memory;


namespace ExamSystem.Infrastructure.Services.Caching
{
    public class MemoryCacheService : ICacheService
    {
        private readonly IMemoryCache _memoryCache;
        public MemoryCacheService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }
        public async Task<T?> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan absoluteExpiration, TimeSpan? slidingExpiration = null)
        {
            return await _memoryCache.GetOrCreateAsync(key, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = absoluteExpiration;
                if (slidingExpiration.HasValue)
                    entry.SlidingExpiration = slidingExpiration.Value;
                return await factory();
            });
        }

        public void Remove(string key)
        {
            _memoryCache.Remove(key);
        }
    }
}
