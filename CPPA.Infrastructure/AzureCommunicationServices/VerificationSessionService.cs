using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using CPPA.SharedKernel.Interfaces;
using CPPA.Infrastructure.Caching;

namespace CPPA.Infrastructure.AzureCommunicationServices
{
    public class VerificationSessionService
    {
        private readonly IDistributedCache _cache;
        private readonly DistributedCacheEntryOptions _cacheOptions;

        public VerificationSessionService(IDistributedCache cache)
        {
            _cache = cache;
            _cacheOptions = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10) // Customize as needed
            };
        }

        public async Task<VerificationData?> GetVerificationAsync(string userId)
        {
            var cachedData = await _cache.GetAsync(userId);
            if (cachedData == null) return null;

            return JsonSerializer.Deserialize<VerificationData>(cachedData);
        }

        public async Task SetVerificationAsync(string userId, VerificationData data)
        {
            var jsonData = JsonSerializer.SerializeToUtf8Bytes(data);
            await _cache.SetAsync(userId, jsonData, _cacheOptions);
        }

        public async Task ClearVerificationAsync(string userId)
        {
            await _cache.RemoveAsync(userId);
        }
    }

    public class VerificationData
    {
        public string? Code { get; set; }
        public DateTime Expiration { get; set; }
        public string? Contact { get; set; }
    }
}


//using System.Collections.Concurrent;
//using Microsoft.Extensions.Caching.Distributed;
//using CPPA.SharedKernel.Interfaces;
//using CPPA.Infrastructure.Caching;

//namespace CPPA.Infrastructure.AzureCommunicationServices
//{
//    public class VerificationSessionService
//    {

//        // OLD VERSION, uses ConcurrentDictionary

//        //private readonly ConcurrentDictionary<string, VerificationData> _verifications = new();

//        //public VerificationData GetVerification(string userId)
//        //{
//        //    _verifications.TryGetValue(userId, out var data);
//        //    return data;
//        //}

//        //public void SetVerification(string userId, VerificationData data)
//        //{
//        //    _verifications[userId] = data;
//        //}

//        //public void ClearVerification(string userId)
//        //{
//        //    _verifications.TryRemove(userId, out _);
//        //}


//        private ICacheService _verifications;
//        private TimeSpan _timeout = TimeSpan.FromMinutes(10);

//        public VerificationSessionService(ICacheService cacheService) { 

//            _verifications = cacheService;

//        }

//        public async Task<VerificationData?> GetVerification(string userId)
//        {
//            VerificationData? data = await _verifications.GetAsync<VerificationData>(userId + "_verification");
//            return data;
//        }

//        public async Task SetVerification(string userId, VerificationData data)
//        {
//            await _verifications.SetAsync(userId + "_verification", data, _timeout);
//        }

//        public async Task ClearVerification(string userId)
//        {
//            await _verifications.RemoveAsync(userId + "_verification");
//        }


//    }

//    public class VerificationData
//    {
//        public string? Code { get; set; }
//        public DateTime Expiration { get; set; }
//        public string? Contact { get; set; }

//    }
//}