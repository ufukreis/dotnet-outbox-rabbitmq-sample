using Microsoft.EntityFrameworkCore;
using OutboxSample.Api.Data;
using OutboxSample.Api.Messaging;

namespace OutboxSample.Api.Workers;

public sealed class OutboxPublisherWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxPublisherWorker> logger) : BackgroundService
{
    private static readonly TimeSpan Delay = TimeSpan.FromSeconds(5);
    private const int BatchSize = 20;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Outbox publisher worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishPendingMessagesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Unexpected error while processing outbox messages.");
            }

            await Task.Delay(Delay, stoppingToken);
        }

        logger.LogInformation("Outbox publisher worker stopped.");
    }

    private async Task PublishPendingMessagesAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var publisher = scope.ServiceProvider.GetRequiredService<IRabbitMqPublisher>();

        var messages = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOn == null)
            .OrderBy(message => message.OccurredOn)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        if (messages.Count == 0)
        {
            return;
        }

        logger.LogInformation("Processing {Count} outbox message(s).", messages.Count);

        foreach (var message in messages)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await publisher.PublishAsync(message.EventType, message.Payload, cancellationToken);

                var now = DateTime.UtcNow;
                message.ProcessedOn = now;
                message.LastAttemptOn = now;
                message.Error = null;

                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Outbox message {MessageId} processed successfully.", message.Id);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                message.RetryCount++;
                message.Error = exception.Message;
                message.LastAttemptOn = DateTime.UtcNow;

                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogWarning(exception,
                    "Outbox message {MessageId} failed. RetryCount: {RetryCount}.",
                    message.Id,
                    message.RetryCount);
            }
        }
    }
}
