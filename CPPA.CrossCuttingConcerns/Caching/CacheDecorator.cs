using MediatR;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Threading;
using System.Threading.Tasks;
using CPPA.SharedKernel.Interfaces;

namespace CPPA.CrossCuttingConcerns.Caching
{
    public class CacheDecorator<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _defaultCacheDuration = TimeSpan.FromMinutes(5);

        public CacheDecorator(IMemoryCache cache)
        {
            _cache = cache;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            // Only cache if request is ICacheableRequest
            if (request is not ICacheableRequest cacheableRequest)
            {
                return await next();
            }

            var cacheKey = cacheableRequest.GetCacheKey();

            if (_cache.TryGetValue(cacheKey, out TResponse cachedResponse))
            {
                return cachedResponse;
            }

            var response = await next();

            _cache.Set(cacheKey, response, _defaultCacheDuration);

            return response;
        }
    }
}
