namespace OutboxSample.Api.Messaging;

public interface IRabbitMqPublisher
{
    Task PublishAsync(string eventType, string payload, CancellationToken cancellationToken);
}
