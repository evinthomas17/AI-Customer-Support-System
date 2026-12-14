using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId);

        Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(string userId);

        Task<int> GetUnreadNotificationCountAsync(string userId);

        Task<IEnumerable<Notification>> GetTicketNotificationsAsync(int ticketId);
    }
}