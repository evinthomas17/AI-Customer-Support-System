
using System.Security.Cryptography;
using System.Text;
using AITicket.Data.Context;
using AITicket.Models.DTOs.ComplaintSummary;
using AITicket.Models.Entities;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AITicket.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComplaintSummaryController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly INotificationService _notificationService;

        public ComplaintSummaryController(
            ApplicationDbContext context,
            IConfiguration configuration,
            INotificationService notificationService)
        {
            _context = context;
            _configuration = configuration;
            _notificationService = notificationService;
        }

        private bool IsDjangoRequestAuthorized()
        {
            var configuredSecret =
                _configuration["IntegrationSettings:DjangoSharedSecret"];

            var receivedSecret =
                Request.Headers["X-Integration-Secret"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(configuredSecret) ||
                string.IsNullOrWhiteSpace(receivedSecret))
                return false;

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(configuredSecret),
                Encoding.UTF8.GetBytes(receivedSecret));
        }

        [HttpPost("{complaintId:int}")]
        public async Task<IActionResult> CreateSummary(
            int complaintId,
            [FromBody] CreateComplaintSummaryDto dto)
        {
            if (!IsDjangoRequestAuthorized())
                return Unauthorized();

            var complaint = await _context.Complaints
                .FirstOrDefaultAsync(c => c.ComplaintId == complaintId);

            if (complaint == null)
                return NotFound(new { message = "Complaint not found." });

            var existingSummary = await _context.ComplaintSummaries
                .FirstOrDefaultAsync(s => s.ComplaintId == complaintId);

            if (existingSummary != null)
                return Ok(new
                {
                    message = "Complaint summary already exists.",
                    complaintId,
                    summaryId = existingSummary.ComplaintSummaryId
                });

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var summary = new ComplaintSummary
            {
                ComplaintId = complaintId,
                IssueSummary = dto.IssueSummary,
                RootCause = dto.RootCause,
                SuggestedSolution = dto.SuggestedSolution,
                Priority = dto.Priority,
                Category = dto.Category,
                GeneratedAt = DateTime.UtcNow
            };

            await _context.ComplaintSummaries.AddAsync(summary);

            complaint.IsProcessed = true;
            complaint.ProcessedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var notificationCount =
                await _notificationService.CreateNotificationsForRoleAsync(
                    "Admin",
                    "New Complaint Summary Received",
                    $"A new complaint summary has been generated for complaint #{complaintId}. " +
                    $"Priority: {dto.Priority}. Category: {dto.Category}. " +
                    "Please review the complaint and assign it to the appropriate team.",
                    "ComplaintSummaryReceived");

            await transaction.CommitAsync();

            return Ok(new
            {
                message = "Complaint summary saved successfully.",
                complaintId,
                summaryId = summary.ComplaintSummaryId,
                notificationsCreated = notificationCount
            });
        }
    }
}
