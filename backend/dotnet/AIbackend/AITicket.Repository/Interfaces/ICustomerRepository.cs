using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<Customer?> GetByUserIdAsync(string userId);

        Task<Customer?> GetCustomerWithComplaintsAsync(int customerId);
    }
}