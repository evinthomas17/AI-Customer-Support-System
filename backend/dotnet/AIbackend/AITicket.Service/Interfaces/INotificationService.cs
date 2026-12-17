
using AITicket.Models.DTOs.Notification;

namespace AITicket.Service.Interfaces
{
    public interface INotificationService
    {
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
