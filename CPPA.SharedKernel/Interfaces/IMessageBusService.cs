using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IMessageBusService
    {
        Task PublishAsync<T>(T message, string topicName);
        Task SubscribeAsync<T>(string topicName, Func<T, Task> handler);
    }
}
