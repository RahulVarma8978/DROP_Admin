using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using CPPA.SharedKernel.Interfaces;
using CPPA.Infrastructure.Caching;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Azure.Amqp.Framing;

namespace CPPA.Infrastructure.AzureCommunicationServices
{
    public class VerificationSessionService
    {
        private readonly ICacheService _cache;
        private readonly ILogger<VerificationSessionService> _logger;
        private const int EXPIRY_MINUTES = 10;

        public VerificationSessionService(ICacheService cache, ILogger<VerificationSessionService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public async Task<VerificationData?> GetVerificationAsync(string userId)
        {
            var cachedData = await _cache.GetAsync<VerificationData>(userId + "_verification");

            _logger.LogInformation($"GetVerificationAsync() called:\nUser Guid: {userId}\nValue: {cachedData}");


            return cachedData;
        }

        public async Task SetVerificationAsync(string userId, VerificationData data)
        {
            await _cache.SetAsync(userId + "_verification", data, TimeSpan.FromMinutes(EXPIRY_MINUTES));
            _logger.LogInformation($"SetVerificationAsync() called:\nUser Guid: {userId}\nValue: {data}");

        }

        public async Task ClearVerificationAsync(string userId)
        {
            await _cache.RemoveAsync(userId + "_verification");
            _logger.LogInformation($"ClearVerificationAsync called:\nUser Guid: {userId}");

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