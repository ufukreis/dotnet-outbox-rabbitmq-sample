using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OutboxSample.Api.Contracts;
using OutboxSample.Api.Data;
using OutboxSample.Api.Entities;
using OutboxSample.Api.Events;

namespace OutboxSample.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(AppDbContext dbContext, ILogger<OrdersController> logger) : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [HttpPost]
    [ProducesResponseType<OrderResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrderResponse>> CreateAsync(
        CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var customerNo = request.CustomerNo.Trim();

        if (string.IsNullOrWhiteSpace(customerNo))
        {
            ModelState.AddModelError(nameof(request.CustomerNo), "CustomerNo is required.");
        }

        if (request.Amount <= 0)
        {
            ModelState.AddModelError(nameof(request.Amount), "Amount must be greater than 0.");
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var now = DateTime.UtcNow;
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerNo = customerNo,
            Amount = request.Amount,
            Status = "Created",
            CreatedAt = now
        };

        var orderCreatedEvent = new OrderCreatedEvent(
            order.Id,
            order.CustomerNo,
            order.Amount,
            now);

        var outboxMessage = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            EventType = nameof(OrderCreatedEvent),
            Payload = JsonSerializer.Serialize(orderCreatedEvent, JsonOptions),
            OccurredOn = now
        };

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.Orders.Add(order);
        dbContext.OutboxMessages.Add(outboxMessage);

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        logger.LogInformation("Order {OrderId} and outbox message {OutboxMessageId} were created in one transaction.",
            order.Id,
            outboxMessage.Id);

        var response = ToResponse(order);

        return Created($"/api/orders/{order.Id}", response);
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<OrderResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetAsync(CancellationToken cancellationToken)
    {
        var orders = await dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedAt)
            .Select(order => new OrderResponse(
                order.Id,
                order.CustomerNo,
                order.Amount,
                order.Status,
                order.CreatedAt))
            .ToListAsync(cancellationToken);

        return Ok(orders);
    }

    private static OrderResponse ToResponse(Order order)
    {
        return new OrderResponse(
            order.Id,
            order.CustomerNo,
            order.Amount,
            order.Status,
            order.CreatedAt);
    }
}
