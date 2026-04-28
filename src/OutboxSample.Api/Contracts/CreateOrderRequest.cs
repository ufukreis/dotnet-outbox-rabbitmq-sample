using System.ComponentModel.DataAnnotations;

namespace OutboxSample.Api.Contracts;

public sealed class CreateOrderRequest
{
    [Required]
    public string CustomerNo { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}
