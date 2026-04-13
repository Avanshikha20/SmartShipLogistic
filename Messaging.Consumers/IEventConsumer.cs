using System.Threading.Tasks;

namespace Messaging.Consumers;

public interface IEventConsumer
{
    Task StartListeningAsync(string queueName, string routingKey);
}
