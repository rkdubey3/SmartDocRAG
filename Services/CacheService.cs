namespace SmartDocsRAG.API.Services
{
    using Microsoft.Extensions.Caching.Memory;

    public class CacheService
    {
        private readonly IMemoryCache _cache;

        public CacheService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public T GetOrCreate<T>(string key, Func<T> create)
        {
            if (!_cache.TryGetValue(key, out T value))
            {
                value = create();
                _cache.Set(key, value, TimeSpan.FromMinutes(30));
            }
            return value;
        }
    }
}
