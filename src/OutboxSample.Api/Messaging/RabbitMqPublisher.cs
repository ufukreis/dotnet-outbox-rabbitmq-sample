using System.Text;
using Microsoft.Extensions.Options;
using OutboxSample.Api.Options;
using RabbitMQ.Client;

namespace OutboxSample.Api.Messaging;

public sealed class RabbitMqPublisher(
    IOptions<RabbitMqOptions> options,
    ILogger<RabbitMqPublisher> logger) : IRabbitMqPublisher
{
    private const string RoutingKey = "order.created";
    private const string QueueName = "orders.created.queue";
    private readonly RabbitMqOptions _options = options.Value;

    public async Task PublishAsync(string eventType, string payload, CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _options.HostName,
            Port = _options.Port,
            UserName = _options.UserName,
            Password = _options.Password
        };

        await using var connection = await factory.CreateConnectionAsync(cancellationToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(
            exchange: _options.ExchangeName,
            type: ExchangeType.Direct,
            durable: true,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            queue: QueueName,
            exchange: _options.ExchangeName,
            routingKey: RoutingKey,
            arguments: null,
            cancellationToken: cancellationToken);

        var body = Encoding.UTF8.GetBytes(payload);
        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            Type = eventType
        };

        await channel.BasicPublishAsync(
            exchange: _options.ExchangeName,
            routingKey: RoutingKey,
            mandatory: false,
            basicProperties: properties,
            body: body,
            cancellationToken: cancellationToken);

        logger.LogInformation("Published {EventType} to RabbitMQ exchange {ExchangeName} with routing key {RoutingKey}.",
            eventType,
            _options.ExchangeName,
            RoutingKey);
    }
}
