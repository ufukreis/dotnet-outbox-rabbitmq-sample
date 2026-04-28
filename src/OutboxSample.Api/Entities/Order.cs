namespace OutboxSample.Api.Entities;

public sealed class Order
{
    public Guid Id { get; set; }

    public string CustomerNo { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
