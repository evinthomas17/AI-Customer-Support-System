
using System.Security.Claims;
using AITicket.Models.DTOs.Customer;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer,Admin")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("{customerId:int}")]
        public async Task<IActionResult> GetCustomerById(int customerId)
        {
            var requesterUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(requesterUserId))
                return Unauthorized();

            bool isAdmin = User.IsInRole("Admin");

            try
            {
                var customer = await _customerService.GetCustomerByIdAsync(
                    customerId,
                    requesterUserId,
                    isAdmin);

                if (customer == null)
                    return NotFound(new { message = "Customer not found." });

                return Ok(customer);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetCustomerByUserId(string userId)
        {
            var requesterUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(requesterUserId))
                return Unauthorized();

            bool isAdmin = User.IsInRole("Admin");

            try
            {
                var customer = await _customerService.GetCustomerByUserIdAsync(
                    userId,
                    requesterUserId,
                    isAdmin);

                if (customer == null)
                    return NotFound(new { message = "Customer not found." });

                return Ok(customer);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpPut("{customerId:int}")]
        public async Task<IActionResult> UpdateCustomer(
            int customerId,
            [FromBody] UpdateCustomerDto dto)
        {
            var requesterUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(requesterUserId))
                return Unauthorized();

            bool isAdmin = User.IsInRole("Admin");

            try
            {
                var customer = await _customerService.UpdateCustomerAsync(
                    customerId,
                    requesterUserId,
                    isAdmin,
                    dto);

                if (customer == null)
                    return NotFound(new { message = "Customer not found." });

                return Ok(customer);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
