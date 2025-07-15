using System.Collections.Concurrent;

namespace CPPA.Infrastructure.AzureCommunicationServices
{
    public class VerificationSessionService
    {
        private readonly ConcurrentDictionary<string, VerificationData> _verifications = new();

        public VerificationData GetVerification(string userId)
        {
            _verifications.TryGetValue(userId, out var data);
            return data;
        }

        public void SetVerification(string userId, VerificationData data)
        {
            _verifications[userId] = data;
        }

        public void ClearVerification(string userId)
        {
            _verifications.TryRemove(userId, out _);
        }
    }

    public class VerificationData
    {
        public string? Code { get; set; }
        public DateTime Expiration { get; set; }
        public string? Contact { get; set; }

    }
}