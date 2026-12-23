using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<Customer?> GetByUserIdAsync(string userId)
        {
            return await _dbSet
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Customer?> GetCustomerWithComplaintsAsync(int customerId)
        {
            return await _dbSet
                .Include(c => c.Complaints)
                    .ThenInclude(complaint => complaint.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }
    }
}