
using System.Security.Claims;
using AITicket.Models.DTOs.Assignments;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TicketAssignmentController : ControllerBase
    {
        private readonly ITicketAssignmentService _assignmentService;

        public TicketAssignmentController(
            ITicketAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        // FIRST-TIME TICKET ASSIGNMENT
        [HttpPost("tickets/{ticketId:int}/assign")]
        [Authorize(Roles = "TeamHead")]
        public async Task<IActionResult> AssignTicket(
            int ticketId,
            [FromBody] CreateTicketAssignmentDto dto)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var result = await _assignmentService.AssignTicketAsync(
                    ticketId,
                    userId,
                    dto);

                return Ok(new
                {
                    message = "Ticket assigned successfully.",
                    assignment = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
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

        // REASSIGN TICKET
        [HttpPost("tickets/{ticketId:int}/reassign")]
        [Authorize(Roles = "TeamHead")]
        public async Task<IActionResult> ReassignTicket(
            int ticketId,
            [FromBody] TicketAssignmentRequestDto dto)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var result = await _assignmentService.ReassignTicketAsync(
                    ticketId,
                    userId,
                    dto);

                return Ok(new
                {
                    message = "Ticket reassigned successfully.",
                    assignment = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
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

        // GET ASSIGNMENT HISTORY FOR A TICKET
        [HttpGet("tickets/{ticketId:int}")]
        [Authorize(Roles = "Admin,TeamHead,Technician")]
        public async Task<IActionResult> GetTicketAssignments(
            int ticketId)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var assignments =
                    await _assignmentService.GetTicketAssignmentsAsync(
                        ticketId,
                        userId,
                        User.IsInRole("Admin"),
                        User.IsInRole("TeamHead"),
                        User.IsInRole("Technician"));

                return Ok(assignments);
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

        // GET ASSIGNMENT HISTORY FOR A TECHNICIAN
        [HttpGet("technicians/{technicianId:int}")]
        [Authorize(Roles = "Admin,TeamHead,Technician")]
        public async Task<IActionResult> GetTechnicianAssignments(
            int technicianId)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var assignments =
                    await _assignmentService.GetTechnicianAssignmentsAsync(
                        technicianId,
                        userId,
                        User.IsInRole("Admin"),
                        User.IsInRole("TeamHead"),
                        User.IsInRole("Technician"));

                return Ok(assignments);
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
    }
}
