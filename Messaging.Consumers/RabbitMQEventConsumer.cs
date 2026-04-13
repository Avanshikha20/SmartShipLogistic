using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Messaging.Consumers;

public class RabbitMQEventConsumer : IEventConsumer
{
    private readonly IConnection _connection;
    private readonly string _exchangeName;
    private IModel _channel;

    public RabbitMQEventConsumer(IConnection connection, string exchangeName = "shipment_events")
    {
        _connection = connection;
        _exchangeName = exchangeName;
    }

    public async Task StartListeningAsync(string queueName, string routingKey)
    {
        _channel = _connection.CreateModel();

        // Declare exchange
        _channel.ExchangeDeclare(
            exchange: _exchangeName,
            type: ExchangeType.Topic,
            durable: true
        );

        // Declare queue
        _channel.QueueDeclare(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        // Bind queue to exchange with routing key
        _channel.QueueBind(
            queue: queueName,
            exchange: _exchangeName,
            routingKey: routingKey
        );

        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += OnMessageReceived;

        _channel.BasicConsume(
            queue: queueName,
            autoAck: false,
            consumerTag: $"consumer-{queueName}",
            consumer: consumer
        );

        await Task.CompletedTask;
    }

    public event Func<string, Task> OnMessageReceivedEvent;

    private async Task OnMessageReceived(object sender, BasicDeliverEventArgs e)
    {
        try
        {
            var body = e.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            // Invoke the handler event
            if (OnMessageReceivedEvent != null)
                await OnMessageReceivedEvent.Invoke(message);

            // Acknowledge the message
            _channel.BasicAck(e.DeliveryTag, false);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing message: {ex.Message}");
            // Reject and requeue
            _channel.BasicNack(e.DeliveryTag, false, true);
        }
    }
}
