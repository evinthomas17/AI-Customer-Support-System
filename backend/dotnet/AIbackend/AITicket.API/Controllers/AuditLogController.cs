using System.Security.Claims;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuditLogController : ControllerBase
    {
        private readonly IAuditLogService _auditLogService;

        public AuditLogController(IAuditLogService auditLogService)
        {
            _auditLogService = auditLogService;
        }

        // GET ALL AUDIT LOGS
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllAuditLogs()
        {
            var logs = await _auditLogService.GetAllAuditLogsAsync();
            return Ok(logs);
        }

        // GET AUDIT LOGS FOR A USER
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Admin,TeamHead,Technician,Customer")]
        public async Task<IActionResult> GetUserAuditLogs(string userId)
        {
            var currentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(currentUserId))
                return Unauthorized();

            // Non-admin users can only view their own logs.
            if (!User.IsInRole("Admin") && currentUserId != userId)
                return Forbid();

            var logs = await _auditLogService.GetUserAuditLogsAsync(userId);

            return Ok(logs);
        }

        // GET AUDIT LOGS FOR AN ENTITY
        [HttpGet("entity/{entityName}/{entityId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetEntityAuditLogs(
            string entityName,
            string entityId)
        {
            var logs = await _auditLogService.GetEntityAuditLogsAsync(
                entityName,
                entityId);

            return Ok(logs);
        }
    }
}