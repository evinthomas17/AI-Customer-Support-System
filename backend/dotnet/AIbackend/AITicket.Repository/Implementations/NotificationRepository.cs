using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class NotificationRepository
        : GenericRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId)
        {
            return await _dbSet
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync(string userId)
        {
            return await _dbSet
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> GetUnreadNotificationCountAsync(string userId)
        {
            return await _dbSet
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task<IEnumerable<Notification>> GetTicketNotificationsAsync(int ticketId)
        {
            return await _dbSet
                .Where(n => n.TicketId == ticketId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }
    }
}