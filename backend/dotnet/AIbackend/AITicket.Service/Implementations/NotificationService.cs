
using AITicket.Models.DTOs.Notification;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        // Get all notifications belonging to a user
        public async Task<IEnumerable<NotificationResponseDto>>
            GetUserNotificationsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            var notifications =
                await _notificationRepository.GetUserNotificationsAsync(userId);

            return notifications.Select(MapToResponseDto);
        }

        // Get unread notifications
        public async Task<IEnumerable<NotificationResponseDto>>
            GetUnreadNotificationsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            var notifications =
                await _notificationRepository.GetUnreadNotificationsAsync(userId);

            return notifications.Select(MapToResponseDto);
        }

        // Get unread notification count
        public async Task<NotificationCountDto>
            GetUnreadNotificationCountAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            var count =
                await _notificationRepository
                    .GetUnreadNotificationCountAsync(userId);

            return new NotificationCountDto
            {
                UnreadCount = count
            };
        }

        // Mark a notification as read or unread
        public async Task<NotificationResponseDto>
            MarkNotificationReadAsync(
                int notificationId,
                string userId,
                MarkNotificationReadDto dto)
        {
            if (notificationId <= 0)
                throw new ArgumentException("Invalid notification ID.");

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var notification =
                await _notificationRepository.GetByIdAsync(notificationId);

            if (notification == null)
                throw new KeyNotFoundException("Notification not found.");

            if (notification.UserId != userId)
                throw new UnauthorizedAccessException(
                    "You are not authorized to update this notification.");

            notification.IsRead = dto.IsRead;

            notification.ReadAt = dto.IsRead
                ? DateTime.UtcNow
                : null;

            _notificationRepository.Update(notification);

            await _notificationRepository.SaveChangesAsync();

            return MapToResponseDto(notification);
        }

        // Mark all unread notifications as read
        public async Task<int> MarkAllNotificationsReadAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            var notifications =
                await _notificationRepository.GetUnreadNotificationsAsync(userId);

            var unreadNotifications = notifications.ToList();

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;

                _notificationRepository.Update(notification);
            }

            if (unreadNotifications.Count > 0)
            {
                await _notificationRepository.SaveChangesAsync();
            }

            return unreadNotifications.Count;
        }

        // Delete a notification
        public async Task DeleteNotificationAsync(
            int notificationId,
            string userId)
        {
            if (notificationId <= 0)
                throw new ArgumentException("Invalid notification ID.");

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            var notification =
                await _notificationRepository.GetByIdAsync(notificationId);

            if (notification == null)
                throw new KeyNotFoundException("Notification not found.");

            if (notification.UserId != userId)
                throw new UnauthorizedAccessException(
                    "You are not authorized to delete this notification.");

            _notificationRepository.Delete(notification);

            await _notificationRepository.SaveChangesAsync();
        }

        // Map entity to response DTO
        private static NotificationResponseDto MapToResponseDto(
            Notification notification)
        {
            return new NotificationResponseDto
            {
                NotificationId = notification.NotificationId,
                TicketId = notification.TicketId,
                Title = notification.Title,
                Message = notification.Message,
                NotificationType = notification.NotificationType,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
                ReadAt = notification.ReadAt
            };
        }
    }
}
