
using System.Security.Claims;
using AITicket.Models.DTOs.Ticket;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // CREATE TICKET FROM PROCESSED COMPLAINT
        [HttpPost("complaint/{complaintId:int}/team/{teamId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTicket(
            int complaintId,
            int teamId)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var result =
                    await _ticketService.CreateTicketFromComplaintAsync(
                        complaintId,
                        teamId,
                        userId);

                return CreatedAtAction(
                    nameof(GetTicketById),
                    new { ticketId = result.TicketId },
                    result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET TICKET BY ID
        [HttpGet("{ticketId:int}")]
        [Authorize(Roles = "Admin,TeamHead,Technician,Customer")]
        public async Task<IActionResult> GetTicketById(int ticketId)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var ticket = await _ticketService.GetTicketByIdAsync(
                    ticketId,
                    userId,
                    User.IsInRole("Admin"),
                    User.IsInRole("TeamHead"),
                    User.IsInRole("Technician"),
                    User.IsInRole("Customer"));

                if (ticket == null)
                    return NotFound(new { message = "Ticket not found." });

                return Ok(ticket);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        [HttpGet("mine")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyTickets()
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var tickets = await _ticketService.GetCustomerTicketsAsync(userId);

            return Ok(tickets);
        }

        // GET TICKETS BY STATUS
        [HttpGet("status/{status}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetTicketsByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return BadRequest(new { message = "Ticket status is required." });

            var tickets =
                await _ticketService.GetTicketsByStatusAsync(status);

            return Ok(tickets);
        }

        // GET TICKETS ASSIGNED TO A TEAM
        [HttpGet("team/{teamId:int}")]
        [Authorize(Roles = "Admin,TeamHead")]
        public async Task<IActionResult> GetTeamTickets(int teamId)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var tickets = await _ticketService.GetTeamTicketsAsync(
                    teamId,
                    userId,
                    User.IsInRole("Admin"),
                    User.IsInRole("TeamHead"));

                return Ok(tickets);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // GET TICKETS ASSIGNED TO A TECHNICIAN
        [HttpGet("technician/{technicianId:int}")]
        [Authorize(Roles = "Admin,TeamHead,Technician")]
        public async Task<IActionResult> GetTechnicianTickets(
            int technicianId)
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var tickets = await _ticketService.GetTechnicianTicketsAsync(
                    technicianId,
                    userId,
                    User.IsInRole("Admin"),
                    User.IsInRole("TeamHead"),
                    User.IsInRole("Technician"));

                return Ok(tickets);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // UPDATE TICKET STATUS
        [HttpPatch("{ticketId:int}/status")]
        [Authorize(Roles = "Admin,TeamHead,Technician")]
        public async Task<IActionResult> UpdateTicketStatus(
            int ticketId,
            [FromBody] UpdateTicketStatusDto dto)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                bool updated =
                    await _ticketService.UpdateTicketStatusAsync(
                        ticketId,
                        userId,
                        User.IsInRole("Admin"),
                        User.IsInRole("TeamHead"),
                        User.IsInRole("Technician"),
                        dto);

                if (!updated)
                    return NotFound(new { message = "Ticket not found." });

                return Ok(new
                {
                    message = "Ticket status updated successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
