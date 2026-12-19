
using AITicket.Models.DTOs.Customer;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerResponseDto?> GetCustomerByIdAsync(
            int customerId,
            string requesterUserId,
            bool isAdmin)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null)
                return null;

            // Customers can only access their own profiles.
            if (!isAdmin && customer.UserId != requesterUserId)
                throw new UnauthorizedAccessException(
                    "You are not authorized to access this customer profile.");

            return MapToDto(customer);
        }

        public async Task<CustomerResponseDto?> GetCustomerByUserIdAsync(
            string userId,
            string requesterUserId,
            bool isAdmin)
        {
            // Customers cannot request another user's profile.
            if (!isAdmin && userId != requesterUserId)
                throw new UnauthorizedAccessException(
                    "You are not authorized to access this customer profile.");

            var customer = await _customerRepository.GetByUserIdAsync(userId);

            return customer == null ? null : MapToDto(customer);
        }

        public async Task<CustomerResponseDto?> UpdateCustomerAsync(
            int customerId,
            string requesterUserId,
            bool isAdmin,
            UpdateCustomerDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null)
                return null;

            // Customers can only update their own profiles.
            if (!isAdmin && customer.UserId != requesterUserId)
                throw new UnauthorizedAccessException(
                    "You are not authorized to update this customer profile.");

            customer.CompanyName = dto.CompanyName?.Trim();
            customer.Department = dto.Department?.Trim();

            _customerRepository.Update(customer);
            await _customerRepository.SaveChangesAsync();

            return MapToDto(customer);
        }

        private static CustomerResponseDto MapToDto(Customer customer)
        {
            return new CustomerResponseDto
            {
                CustomerId = customer.CustomerId,
                CompanyName = customer.CompanyName,
                Department = customer.Department,
                CreatedAt = customer.CreatedAt
            };
        }
    }
}
