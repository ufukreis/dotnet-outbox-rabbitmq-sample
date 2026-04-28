using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OutboxSample.Api.Contracts;
using OutboxSample.Api.Data;

namespace OutboxSample.Api.Controllers;

[ApiController]
[Route("api/outbox-messages")]
public sealed class OutboxMessagesController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<OutboxMessageResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OutboxMessageResponse>>> GetAsync(CancellationToken cancellationToken)
    {
        var messages = await dbContext.OutboxMessages
            .AsNoTracking()
            .OrderByDescending(message => message.OccurredOn)
            .Select(message => new OutboxMessageResponse(
                message.Id,
                message.EventType,
                message.Payload,
                message.OccurredOn,
                message.ProcessedOn,
                message.RetryCount,
                message.Error,
                message.LastAttemptOn))
            .ToListAsync(cancellationToken);

        return Ok(messages);
    }
}
