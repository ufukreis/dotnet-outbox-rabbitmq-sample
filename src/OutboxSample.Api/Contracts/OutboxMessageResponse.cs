namespace OutboxSample.Api.Contracts;

public sealed record OutboxMessageResponse(
    Guid Id,
    string EventType,
    string Payload,
    DateTime OccurredOn,
    DateTime? ProcessedOn,
    int RetryCount,
    string? Error,
    DateTime? LastAttemptOn);
