using RabbitMQ.Client;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Messaging.Publishers;

public interface IEventPublisher
{
    Task PublishAsync<T>(T @event, string routingKey) where T : class;
}

public class RabbitMQEventPublisher : IEventPublisher
{
    private readonly IConnection _connection;
    private readonly string _exchangeName;

    public RabbitMQEventPublisher(IConnection connection, string exchangeName = "shipment_events")
    {
        _connection = connection;
        _exchangeName = exchangeName;
    }

    public async Task PublishAsync<T>(T @event, string routingKey) where T : class
    {
        using (var channel = _connection.CreateModel())
        {
            // Declare exchange (durable, topic-based)
            channel.ExchangeDeclare(
                exchange: _exchangeName,
                type: ExchangeType.Topic,
                durable: true
            );

            // Serialize event to JSON
            var message = JsonSerializer.Serialize(@event);
            var body = System.Text.Encoding.UTF8.GetBytes(message);

            // Publish message
            var properties = channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.ContentType = "application/json";

            channel.BasicPublish(
                exchange: _exchangeName,
                routingKey: routingKey,
                basicProperties: properties,
                body: body
            );
        }

        await Task.CompletedTask;
    }
}
