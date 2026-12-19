
using AITicket.Models.DTOs.Customer;

namespace AITicket.Service.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerResponseDto?> GetCustomerByIdAsync(
            int customerId,
            string requesterUserId,
            bool isAdmin);

        Task<CustomerResponseDto?> GetCustomerByUserIdAsync(
            string userId,
            string requesterUserId,
            bool isAdmin);

        Task<CustomerResponseDto?> UpdateCustomerAsync(
            int customerId,
            string requesterUserId,
            bool isAdmin,
            UpdateCustomerDto dto);
    }
}
