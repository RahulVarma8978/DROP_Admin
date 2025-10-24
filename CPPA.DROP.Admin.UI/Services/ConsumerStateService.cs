using CPPA.SharedKernel.DTOs.Consumers;

namespace CPPA.DROP.Admin.UI.Services
{
    public class ConsumerStateService
    {
        private ConsumerReadDto? _cachedConsumer;
        private Guid _cachedDropRequestId;
        private DateTime _cacheTime;
        private readonly TimeSpan _cacheExpiration = TimeSpan.FromMinutes(5);

        public void SetConsumer(ConsumerReadDto consumer, Guid dropRequestId)
        {
            _cachedConsumer = consumer;
            _cachedDropRequestId = dropRequestId;
            _cacheTime = DateTime.UtcNow;
        }

        public ConsumerReadDto? GetConsumer(Guid dropRequestId)
        {
            // Check if cache is valid
            if (_cachedConsumer != null &&
                _cachedDropRequestId == dropRequestId &&
                (DateTime.UtcNow - _cacheTime) < _cacheExpiration)
            {
                return _cachedConsumer;
            }

            return null;
        }

        public void ClearCache()
        {
            _cachedConsumer = null;
            _cachedDropRequestId = Guid.Empty;
        }
    }
}