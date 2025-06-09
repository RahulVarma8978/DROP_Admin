using Azure.Messaging.ServiceBus;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Text.Json;

namespace CPPA.Infrastructure.Messaging
{
    public class AzureServiceBusService : IMessageBusService
    {
        private readonly ServiceBusClient _serviceBusClient;

        public AzureServiceBusService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AzureServiceBus");
            _serviceBusClient = new ServiceBusClient(connectionString);
        }

        public async Task PublishAsync<T>(T message, string topicName)
        {
            var sender = _serviceBusClient.CreateSender(topicName);

            var messageBody = JsonSerializer.Serialize(message);
            var serviceBusMessage = new ServiceBusMessage(messageBody);

            await sender.SendMessageAsync(serviceBusMessage);
        }

        public async Task SubscribeAsync<T>(string topicName, Func<T, Task> handler)
        {
            // NOTE: For production, you'd use ServiceBusProcessor instead for full Subscription
            var processor = _serviceBusClient.CreateProcessor(topicName, subscriptionName: "default", new ServiceBusProcessorOptions());

            processor.ProcessMessageAsync += async args =>
            {
                var body = args.Message.Body.ToString();
                var deserializedMessage = JsonSerializer.Deserialize<T>(body);
                if (deserializedMessage != null)
                {
                    await handler(deserializedMessage);
                }
                await args.CompleteMessageAsync(args.Message);
            };

            processor.ProcessErrorAsync += args =>
            {
                // Log or handle error properly
                return Task.CompletedTask;
            };

            await processor.StartProcessingAsync();
        }
    }
}
