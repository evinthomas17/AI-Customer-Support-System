using AITicket.Models.DTOs.Customer;

namespace AITicket.Service.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerResponseDto?> GetCustomerByIdAsync(int customerId);

        Task<CustomerResponseDto?> GetCustomerByUserIdAsync(string userId);

        Task<CustomerResponseDto?> UpdateCustomerAsync(
            int customerId,
            UpdateCustomerDto dto);
    }
}