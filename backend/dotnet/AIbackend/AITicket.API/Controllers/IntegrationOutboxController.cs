
using AITicket.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class IntegrationOutboxController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public IntegrationOutboxController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/IntegrationOutbox/failed
        [HttpGet("failed")]
        public async Task<IActionResult> GetFailedEvents(
            CancellationToken cancellationToken)
        {
            var failedEvents = await _context.IntegrationOutbox
                .AsNoTracking()
                .Where(e => e.Status == "Failed")
                .OrderByDescending(e => e.CreatedAt)
                .Select(e => new
                {
                    e.Id,
                    e.EventType,
                    e.ExternalEventId,
                    e.Status,
                    e.RetryCount,
                    e.CreatedAt,
                    e.LastError
                })
                .ToListAsync(cancellationToken);

            return Ok(new
            {
                count = failedEvents.Count,
                events = failedEvents
            });
        }


        // POST: api/IntegrationOutbox/{id}/retry
        [HttpPost("{id:int}/retry")]
        public async Task<IActionResult> RetryFailedEvent(
            int id,
            CancellationToken cancellationToken)
        {
            var outboxEvent = await _context.IntegrationOutbox
                .FirstOrDefaultAsync(
                    e => e.Id == id,
                    cancellationToken);

            if (outboxEvent == null)
            {
                return NotFound(new
                {
                    message = "Outbox event not found."
                });
            }

            if (outboxEvent.Status != "Failed")
            {
                return BadRequest(new
                {
                    message = "Only failed events can be retried."
                });
            }

            outboxEvent.Status = "Pending";
            outboxEvent.RetryCount = 0;
            outboxEvent.NextAttemptAt = null;
            outboxEvent.LastError = null;
            outboxEvent.ProcessedAt = null;

            await _context.SaveChangesAsync(cancellationToken);

            return Ok(new
            {
                message = "Outbox event queued for retry successfully.",
                eventId = outboxEvent.Id,
                externalEventId = outboxEvent.ExternalEventId,
                status = outboxEvent.Status
            });
        }

    }
}
