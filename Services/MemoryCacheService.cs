using Microsoft.Extensions.Caching.Memory;

namespace BrokerMetrics.Gpt.Api.Services;
public class MemoryCacheService
{
    private readonly MemoryCache _cache;

    private readonly MemoryCacheEntryOptions defaultOptions = new()
    {
        SlidingExpiration = TimeSpan.FromSeconds(600)
    };

    public MemoryCacheService() : this(new MemoryCacheOptions()) { }
    public MemoryCacheService(MemoryCacheOptions cacheOptions) => _cache = new MemoryCache(cacheOptions);
    public void Remove(string key) => _cache.Remove(key);
    public bool TryGetValue<T>(string key, out T? result) => _cache.TryGetValue(key, out result);
    public T Set<T>(string key, T value, int overrideTimeoutSec = 600)
    {
        var options = overrideTimeoutSec == 600 ? defaultOptions : new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromSeconds(overrideTimeoutSec)
        };

        return _cache.Set(key, value, options);
    }
}

