namespace OutboxSample.Api.Events;

public sealed record OrderCreatedEvent(
    Guid OrderId,
    string CustomerNo,
    decimal Amount,
    DateTime OccurredOn);
