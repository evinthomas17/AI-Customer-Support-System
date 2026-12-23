
using AITicket.Data.Context;
using AITicket.Service.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace AITicket.Service.Implementations
{
    public class OutboxBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OutboxBackgroundService> _logger;

        private const int BatchSize = 10;
        private const int MaxRetries = 5;
        private const int ProcessingLeaseMinutes = 2;

        public OutboxBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<OutboxBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Outbox Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessPendingEventsAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred while processing outbox events.");
                }

                try
                {
                    await Task.Delay(
                        TimeSpan.FromSeconds(10),
                        stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }

            _logger.LogInformation(
                "Outbox Background Service stopped.");
        }

        private async Task ProcessPendingEventsAsync(
            CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var djangoService = scope.ServiceProvider
                .GetRequiredService<IDjangoIntegrationService>();

            // Atomically claim events so another worker
            // cannot claim the same locked rows.
            var sql = $@"
                ;WITH EventsToClaim AS
                (
                    SELECT TOP (@BatchSize) *
                    FROM [dbo].[IntegrationOutbox]
                        WITH (UPDLOCK, READPAST, ROWLOCK)
                    WHERE
                    (
                        Status = 'Pending'
                        AND
                        (
                            NextAttemptAt IS NULL
                            OR NextAttemptAt <= SYSUTCDATETIME()
                        )
                    )
                    OR
                    (
                        Status = 'Processing'
                        AND NextAttemptAt <= SYSUTCDATETIME()
                    )
                    ORDER BY CreatedAt
                )
                UPDATE EventsToClaim
                SET
                    Status = 'Processing',
                    NextAttemptAt = DATEADD(
                        MINUTE,
                        {ProcessingLeaseMinutes},
                        SYSUTCDATETIME()
                    )
                OUTPUT INSERTED.*;
            ";

            var batchSizeParameter =
                new SqlParameter("@BatchSize", BatchSize);

            var claimedEvents = await context.IntegrationOutbox
                .FromSqlRaw(sql, batchSizeParameter)
                .ToListAsync(cancellationToken);

            foreach (var outboxEvent in claimedEvents)
            {
                try
                {
                    await djangoService.SendEventAsync(
                        outboxEvent.EventType,
                        outboxEvent.ExternalEventId,
                        outboxEvent.Payload,
                        cancellationToken);

                    outboxEvent.Status = "Processed";
                    outboxEvent.ProcessedAt = DateTime.UtcNow;
                    outboxEvent.LastError = null;
                    outboxEvent.NextAttemptAt = null;

                    _logger.LogInformation(
                        "Outbox event {EventId} processed successfully.",
                        outboxEvent.ExternalEventId);
                }
                catch (OperationCanceledException)
                    when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    outboxEvent.RetryCount++;
                    outboxEvent.LastError = ex.Message;
                    outboxEvent.ProcessedAt = null;

                    if (outboxEvent.RetryCount >= MaxRetries)
                    {
                        outboxEvent.Status = "Failed";
                        outboxEvent.NextAttemptAt = null;
                    }
                    else
                    {
                        var delaySeconds = Math.Pow(
                            2,
                            outboxEvent.RetryCount);

                        outboxEvent.Status = "Pending";

                        outboxEvent.NextAttemptAt =
                            DateTime.UtcNow.AddSeconds(delaySeconds);
                    }

                    _logger.LogError(
                        ex,
                        "Failed to deliver outbox event {EventId}. Retry {RetryCount}.",
                        outboxEvent.ExternalEventId,
                        outboxEvent.RetryCount);
                }

                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
