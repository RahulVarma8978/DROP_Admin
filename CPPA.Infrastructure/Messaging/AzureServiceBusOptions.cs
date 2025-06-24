namespace CPPA.Infrastructure.Messaging
{
    public class AzureServiceBusOptions
    {
        // need to configure in user secrets
        public string ConnectionString { get; set; } = string.Empty;
        public string TopicName { get; set; } = string.Empty;
        public string SubscriptionName { get; set; } = string.Empty;
        public int MaxConcurrentCalls { get; set; }
    }
}
