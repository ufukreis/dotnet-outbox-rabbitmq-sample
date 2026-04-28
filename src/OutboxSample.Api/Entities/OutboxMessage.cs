namespace OutboxSample.Api.Entities;

public sealed class OutboxMessage
{
    public Guid Id { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string Payload { get; set; } = string.Empty;

    public DateTime OccurredOn { get; set; }

    public DateTime? ProcessedOn { get; set; }

    public int RetryCount { get; set; }

    public string? Error { get; set; }

    public DateTime? LastAttemptOn { get; set; }
}
