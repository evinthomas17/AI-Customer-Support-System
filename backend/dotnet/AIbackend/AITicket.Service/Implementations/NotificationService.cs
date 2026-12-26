using AITicket.Models.DTOs.Notification;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AITicket.Service.Implementations
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public NotificationService(
            INotificationRepository notificationRepository,
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _notificationRepository = notificationRepository;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // Create notification for one user
        public async Task<NotificationResponseDto> CreateNotificationAsync(
            string userId,
            string title,
            string message,
            string notificationType,
            int? ticketId = null)
        {
            ValidateNotificationDetails(title, message, notificationType);

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.");

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (!user.IsActive)
                throw new InvalidOperationException(
                    "Cannot notify an inactive user.");

            var notifications = await CreateNotificationsAsync(
                new[] { user },
                title,
                message,
                notificationType,
                ticketId);

            return MapToResponseDto(notifications[0]);
        }

        // Create notifications for multiple selected users
        public async Task<int> CreateNotificationsForUsersAsync(
            IEnumerable<string> userIds,
            string title,
            string message,
            string notificationType,
            int? ticketId = null)
        {
            ValidateNotificationDetails(title, message, notificationType);

            if (userIds == null)
                throw new ArgumentNullException(nameof(userIds));

            var distinctUserIds = userIds
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct(StringComparer.Ordinal)
                .ToList();

            if (distinctUserIds.Count == 0)
                throw new ArgumentException(
                    "At least one valid user ID is required.");

            var users = new List<User>();

            foreach (var userId in distinctUserIds)
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null)
                    throw new KeyNotFoundException(
                        $"User with ID '{userId}' was not found.");

                if (!user.IsActive)
                    continue;

                users.Add(user);
            }

            if (users.Count == 0)
                return 0;

            var notifications = await CreateNotificationsAsync(
                users,
                title,
                message,
                notificationType,
                ticketId);

            return notifications.Count;
        }

        // Create notifications for all active users in a role
        public async Task<int> CreateNotificationsForRoleAsync(
            string roleName,
            string title,
            string message,
            string notificationType,
            int? ticketId = null)
        {
            ValidateNotificationDetails(title, message, notificationType);

            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("Role name is required.");

            if (!await _roleManager.RoleExistsAsync(roleName))
                throw new KeyNotFoundException(
                    $"Role '{roleName}' does not exist.");

            var roleUsers =
                await _userManager.GetUsersInRoleAsync(roleName);

            var activeUsers = roleUsers
                .Where(user => user.IsActive)
                .ToList();

            if (activeUsers.Count == 0)
                return 0;

            var notifications = await CreateNotificationsAsync(
                activeUsers,
                title,
                message,
                notificationType,
                ticketId);

            return notifications.Count;
        }

        // Shared notification creation logic
        private async Task<List<Notification>> CreateNotificationsAsync(
            IEnumerable<User> users,
            string title,
            string message,
            string notificationType,
            int? ticketId)
        {
            var notifications = users.Select(user => new Notification
            {
                UserId = user.Id,
                TicketId = ticketId,
                Title = title,
                Message = message,
                NotificationType = notificationType,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            foreach (var notification in notifications)
            {
                await _notificationRepository.AddAsync(notification);
            }

            await _notificationRepository.SaveChangesAsync();

            return notifications;
        }

        // Validate notification details
        private static void ValidateNotificationDetails(
            string title,
            string message,
            string notificationType)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Notification title is required.");

            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Notification message is required.");

            if (string.IsNullOrWhiteSpace(notificationType))
                throw new ArgumentException(
                    "Notification type is required.");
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