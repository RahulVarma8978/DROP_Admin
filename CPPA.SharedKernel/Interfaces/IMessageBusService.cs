using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IMessageBusService
    {
        Task PublishAsync<T>(T message, string topicName);

        Task PublishAsync<T>(string message, T payload, string topicName);

        Task PublishAsync<TOld, TNew>(
            string messageType,
            TOld oldPayload,
            TNew newPayload,
            string topicName);
        Task SubscribeAsync<T>(string topicName, Func<T, Task> handler);
    }
}
