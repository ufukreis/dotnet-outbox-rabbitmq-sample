namespace OutboxSample.Api.Contracts;

public sealed record OrderResponse(
    Guid Id,
    string CustomerNo,
    decimal Amount,
    string Status,
    DateTime CreatedAt);
