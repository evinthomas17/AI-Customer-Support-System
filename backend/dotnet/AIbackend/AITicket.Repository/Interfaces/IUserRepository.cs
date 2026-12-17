
using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(string userId);

        Task<User?> GetByEmailAsync(string email);

        Task<IEnumerable<User>> GetAllUsersAsync();

        Task<IEnumerable<User>> GetActiveUsersAsync();

        void Update(User user);

        Task<int> SaveChangesAsync();
    }
}
