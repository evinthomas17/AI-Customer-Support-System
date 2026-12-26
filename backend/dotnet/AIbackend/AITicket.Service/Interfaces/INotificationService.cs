using AITicket.Models.DTOs.Notification;

namespace AITicket.Service.Interfaces
{
    public interface INotificationService
    {
        // Create notification for one user
        Task<NotificationResponseDto> CreateNotificationAsync(
            string userId,
            string title,
            string message,
            string notificationType,
            int? ticketId = null);

        // Create notifications for multiple selected users
        Task<int> CreateNotificationsForUsersAsync(
            IEnumerable<string> userIds,
            string title,
            string message,
            string notificationType,
            int? ticketId = null);

        // Create notifications for all active users in a role
        Task<int> CreateNotificationsForRoleAsync(
            string roleName,
            string title,
            string message,
            string notificationType,
            int? ticketId = null);

        Task<IEnumerable<NotificationResponseDto>> GetUserNotificationsAsync(
            string userId);

        Task<IEnumerable<NotificationResponseDto>> GetUnreadNotificationsAsync(
            string userId);

        Task<NotificationCountDto> GetUnreadNotificationCountAsync(
            string userId);

        Task<NotificationResponseDto> MarkNotificationReadAsync(
            int notificationId,
            string userId,
            MarkNotificationReadDto dto);

        Task<int> MarkAllNotificationsReadAsync(string userId);

        Task DeleteNotificationAsync(int notificationId, string userId);
    }
}