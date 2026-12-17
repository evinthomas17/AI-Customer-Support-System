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

        public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            return customer == null ? null : MapToDto(customer);
        }

        public async Task<CustomerResponseDto?> GetCustomerByUserIdAsync(string userId)
        {
            var customer = await _customerRepository.GetByUserIdAsync(userId);

            return customer == null ? null : MapToDto(customer);
        }

        public async Task<CustomerResponseDto?> UpdateCustomerAsync(
            int customerId,
            UpdateCustomerDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);

            if (customer == null)
                return null;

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