
using System.Security.Claims;
using AITicket.Models.DTOs.Technicians;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TechnicianController : ControllerBase
    {
        private readonly ITechnicianService _technicianService;

        public TechnicianController(
            ITechnicianService technicianService)
        {
            _technicianService = technicianService;
        }

        // GET: api/Technician/{technicianId}
        [HttpGet("{technicianId:int}")]
        [Authorize(Roles = "Admin,TeamHead,Technician")]
        public async Task<IActionResult> GetTechnicianById(int technicianId)
        {
            try
            {
                var (userId, isAdmin) = GetRequester();
                var technician = await _technicianService.GetTechnicianByIdAsync(
                    technicianId, userId, isAdmin);

                if (technician == null)
                    return NotFound(new { message = "Technician not found." });

                return Ok(technician);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // GET: api/Technician/user/{userId}
        [HttpGet("user/{userId}")]
        [Authorize(Roles = "Admin,TeamHead,Technician")]
        public async Task<IActionResult> GetTechnicianByUserId(string userId)
        {
            try
            {
                var (requesterUserId, isAdmin) = GetRequester();
                var technician = await _technicianService.GetTechnicianByUserIdAsync(
                    userId, requesterUserId, isAdmin);

                if (technician == null)
                    return NotFound(new { message = "Technician not found." });

                return Ok(technician);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // GET: api/Technician/team/{teamId}
        [HttpGet("team/{teamId:int}")]
        [Authorize(Roles = "Admin,TeamHead,Technician")]
        public async Task<IActionResult> GetTechniciansByTeam(int teamId)
        {
            try
            {
                var (userId, isAdmin) = GetRequester();
                var technicians = await _technicianService.GetTechniciansByTeamAsync(
                    teamId, userId, isAdmin);

                return Ok(technicians);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // GET: api/Technician/team/{teamId}/available
        [HttpGet("team/{teamId:int}/available")]
        [Authorize(Roles = "Admin,TeamHead,Technician")]
        public async Task<IActionResult> GetAvailableTechnicians(int teamId)
        {
            try
            {
                var (userId, isAdmin) = GetRequester();
                var technicians = await _technicianService.GetAvailableTechniciansAsync(
                    teamId, userId, isAdmin);

                return Ok(technicians);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // PUT: api/Technician/{technicianId}
        [HttpPut("{technicianId:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTechnician(
            int technicianId,
            [FromBody] UpdateTechnicianDto dto)
        {
            try
            {
                var technician =
                    await _technicianService.UpdateTechnicianAsync(
                        technicianId, dto);

                if (technician == null)
                    return NotFound(new { message = "Technician not found." });

                return Ok(technician);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PATCH: api/Technician/{technicianId}/availability
        [HttpPatch("{technicianId:int}/availability")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTechnicianAvailability(
            int technicianId,
            [FromBody] UpdateTechnicianAvailabilityDto dto)
        {
            var updated =
                await _technicianService.UpdateTechnicianAvailabilityAsync(
                    technicianId, dto);

            if (!updated)
                return NotFound(new { message = "Technician not found." });

            return Ok(new
            {
                message = "Technician availability updated successfully."
            });
        }

        private (string UserId, bool IsAdmin) GetRequester()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException(
                    "Authenticated user ID was not found.");

            return (userId, User.IsInRole("Admin"));
        }
    }
}
