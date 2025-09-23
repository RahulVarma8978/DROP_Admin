using Azure.Identity;
using Azure.Messaging.ServiceBus;
using CPPA.SharedKernel.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace CPPA.Infrastructure.Messaging
{
    public class AzureServiceBusService : IMessageBusService, IAsyncDisposable
    {
        private readonly ServiceBusClient _client;
        private readonly AzureServiceBusOptions _opts;

        public AzureServiceBusService(IOptions<AzureServiceBusOptions> opts)
        {
            _opts = opts.Value;

            // Check if "ConnectionString" is a namespace or a full connection string

            // In the "AzureServiceBus" section, we're configuring either of these for the "ConnectionString" property:
            // 1) A full connection string that starts with "endpoint=sb://..."
            // 2) A fully-qualified namespace like "my-service-bus-namespace.servicebus.windows.net" (in which case we use DefaultAzureCredential)
            // Until we have a better way to distinguish, we'll just check if it starts with "endpoint="

            // IMPORTANT: For local development, use a full connection string with shared access key and shared access key name
            // TODO: Setup the managed identity for this service for local credentials

            if (_opts.ConnectionString.ToLower().StartsWith("endpoint="))
            {
                // Full connection string provided
                _client = new ServiceBusClient(_opts.ConnectionString);
            }
            else
            {
                var credential = new DefaultAzureCredential(); // uses container app MI 
                _client = new ServiceBusClient(_opts.ConnectionString, credential);
            }
        }

        public async Task PublishAsync<T>(T message, string topicName)
        {
            var sender = _client.CreateSender(topicName);
            var body = JsonSerializer.Serialize(message);
            await sender.SendMessageAsync(new ServiceBusMessage(body));
        }

        public async Task PublishAsync<T>(string message, T payload, string topicName)
        {
            var envelope = new
            {
                Message = message,
                Payload = payload,
                TimestampUtc = DateTime.UtcNow
            };

            var sender = _client.CreateSender(topicName);
            var json = JsonSerializer.Serialize(envelope, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            var sbMsg = new ServiceBusMessage(Encoding.UTF8.GetBytes(json))
            {
                ContentType = "application/json"
            };

            await sender.SendMessageAsync(sbMsg);
        }

        /// <summary>
        /// Publish both old and new payloads under a message type.
        /// </summary>
        public async Task PublishAsync<TOld, TNew>(
            string messageType,
            TOld oldPayload,
            TNew newPayload,
            string topicName)
        {
            var envelope = new
            {
                MessageType = messageType,
                OldData = oldPayload,
                NewData = newPayload,
                Timestamp = DateTime.UtcNow
            };

            var sender = _client.CreateSender(topicName);
            var body = JsonSerializer.Serialize(envelope, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            var sbMsg = new ServiceBusMessage(Encoding.UTF8.GetBytes(body))
            {
                ContentType = "application/json"
            };

            await sender.SendMessageAsync(sbMsg);
        }

        public async Task SubscribeAsync<T>(string topicName, Func<T, Task> handler)
        {
            var processor = _client.CreateProcessor(
                topicName,
                _opts.SubscriptionName,
                new ServiceBusProcessorOptions
                {
                    MaxConcurrentCalls = _opts.MaxConcurrentCalls,
                    AutoCompleteMessages = false
                });

            processor.ProcessMessageAsync += async args =>
            {
                // 1) Get the raw bytes & convert to string
                var bytes = args.Message.Body.ToArray();
                var payload = Encoding.UTF8.GetString(bytes);

                T messageObj;

                // 2) If T == string, just cast the raw payload
                if (typeof(T) == typeof(string))
                {
                    // cast required because T may not actually be string at compile time
                    messageObj = (T)(object)payload!;
                }
                else
                {
                    // 3) Otherwise deserialize JSON into T
                    messageObj = JsonSerializer.Deserialize<T>(payload)!;
                }

                // 4) Invoke the handler
                await handler(messageObj!);

                // 5) Complete the message
                await args.CompleteMessageAsync(args.Message, args.CancellationToken);
            };

            processor.ProcessErrorAsync += args =>
            {
                // TODO: log args.Exception
                return Task.CompletedTask;
            };

            await processor.StartProcessingAsync();
        }


        public async ValueTask DisposeAsync()
        {
            await _client.DisposeAsync();
        }
    }
}
