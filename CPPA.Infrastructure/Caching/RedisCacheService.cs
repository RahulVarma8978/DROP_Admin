using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.Caching
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly ILogger<RedisCacheService> _logger;

        public RedisCacheService(IDistributedCache distributedCache, ILogger<RedisCacheService> logger)
        {
            _distributedCache = distributedCache;
            _logger = logger;
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            var value = await _distributedCache.GetStringAsync(key);
            if (string.IsNullOrEmpty(value))
            {
                //_logger.Log(LogLevel.Information, $"Distributed Cache GetAsync() called:\nKey: {key}\nValue: {default}");
                return default;
            }

            var deserializedValue = JsonSerializer.Deserialize<T>(value);

            //_logger.Log(LogLevel.Information, $"Distributed Cache GetAsync() called:\nKey: {key}\nValue: {deserializedValue}");

            return deserializedValue;
            
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null)
        {
            var options = new DistributedCacheEntryOptions();
            if (expiration.HasValue)
                options.SetAbsoluteExpiration(expiration.Value);

            var serialized = JsonSerializer.Serialize(value);
            await _distributedCache.SetStringAsync(key, serialized, options);

            //_logger.Log(LogLevel.Information, $"Distributed Cache SetAsync() called:\nKey: {key}\nValue: {value}");
        }

        public async Task RemoveAsync(string key)
        {
            await _distributedCache.RemoveAsync(key);
            //_logger.Log(LogLevel.Information, $"Distributed Cache RemoveAsync() called:\nKey: {key}");
        }
    }
}
