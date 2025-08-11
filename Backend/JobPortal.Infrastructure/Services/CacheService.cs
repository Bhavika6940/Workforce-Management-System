using JobPortal.Application.Interfaces.Shared;
using Microsoft.Extensions.Caching.Memory;

namespace JobPortal.Infrastructure.Services
{
    public class CacheService : ICacheService
    {
        private readonly IMemoryCache _cache;

        public CacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public async Task<T> GetOrAddAsync<T>(string key, Func<Task<T>> factory, TimeSpan? absoluteExpiration = null)
        {
            if (_cache.TryGetValue(key, out T? value))
                return value;

            value = await factory();
            _cache.Set(key, value, absoluteExpiration ?? TimeSpan.FromHours(1));

            return value;
        }

        public void Remove(string key)
        {
            _cache.Remove(key);
        }
    }
}