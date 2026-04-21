using CurrencyConverter.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace CurrencyConverter.Infrastructure.Caching;

public sealed class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;

    public MemoryCacheService(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        TimeSpan ttl,
        Func<CancellationToken, Task<T>> factory,
        CancellationToken cancellationToken = default)
    {
        if (_memoryCache.TryGetValue<T>(key, out var cachedValue) && cachedValue is not null)
        {
            return cachedValue;
        }

        var computedValue = await factory(cancellationToken);
        _memoryCache.Set(key, computedValue, ttl);
        return computedValue;
    }
}
