
using AITicket.Models.DTOs.Notification;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(
            INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException(
                    "User ID not found.");
        }

        // GET: api/Notification
        [HttpGet]
        public async Task<IActionResult> GetUserNotifications()
        {
            var userId = GetCurrentUserId();

            var notifications =
                await _notificationService.GetUserNotificationsAsync(userId);

            return Ok(notifications);
        }

        // GET: api/Notification/unread
        [HttpGet("unread")]
        public async Task<IActionResult> GetUnreadNotifications()
        {
            var userId = GetCurrentUserId();

            var notifications =
                await _notificationService.GetUnreadNotificationsAsync(userId);

            return Ok(notifications);
        }

        // GET: api/Notification/unread-count
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadNotificationCount()
        {
            var userId = GetCurrentUserId();

            var count =
                await _notificationService.GetUnreadNotificationCountAsync(userId);

            return Ok(count);
        }

        // PATCH: api/Notification/{notificationId}/read
        [HttpPatch("{notificationId:int}/read")]
        public async Task<IActionResult> MarkNotificationRead(
            int notificationId,
            [FromBody] MarkNotificationReadDto dto)
        {
            try
            {
                var userId = GetCurrentUserId();

                var notification =
                    await _notificationService.MarkNotificationReadAsync(
                        notificationId,
                        userId,
                        dto);

                return Ok(notification);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // PATCH: api/Notification/read-all
        [HttpPatch("read-all")]
        public async Task<IActionResult> MarkAllNotificationsRead()
        {
            var userId = GetCurrentUserId();

            var updatedCount =
                await _notificationService.MarkAllNotificationsReadAsync(userId);

            return Ok(new
            {
                message = "All notifications marked as read.",
                updatedCount
            });
        }

        // DELETE: api/Notification/{notificationId}
        [HttpDelete("{notificationId:int}")]
        public async Task<IActionResult> DeleteNotification(
            int notificationId)
        {
            try
            {
                var userId = GetCurrentUserId();

                await _notificationService.DeleteNotificationAsync(
                    notificationId,
                    userId);

                return Ok(new
                {
                    message = "Notification deleted successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
