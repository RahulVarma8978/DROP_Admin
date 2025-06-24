using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CPPA.Infrastructure.Messaging
{
    public class ServiceBusLogSubscriber : BackgroundService
    {
        private readonly IMessageBusService _bus;
        private readonly ILogMessageHandler _handler;
        private readonly ILogger<ServiceBusLogSubscriber> _logger;
        private readonly AzureServiceBusOptions _opts;

        public ServiceBusLogSubscriber(
            IMessageBusService bus,
            ILogMessageHandler handler,
            IOptions<AzureServiceBusOptions> opts,
            ILogger<ServiceBusLogSubscriber> logger)
        {
            _bus = bus;
            _handler = handler;
            _opts = opts.Value;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Starting ServiceBusLogSubscriber on topic {Topic} [{Subscription}]", "+ ", _opts.TopicName, _opts.SubscriptionName);

            await _bus.SubscribeAsync<string>(
                _opts.TopicName,
                async payload =>
                {
                    try
                    {
                        await _handler.HandleAsync(payload, stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error handling log message");
                    }
                });

            // Keep the service running
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
