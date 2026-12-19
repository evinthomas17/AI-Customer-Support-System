
using AITicket.Models.DTOs.Solutions;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SolutionReviewController : ControllerBase
    {
        private readonly ISolutionReviewService _solutionReviewService;

        public SolutionReviewController(
            ISolutionReviewService solutionReviewService)
        {
            _solutionReviewService = solutionReviewService;
        }

        // Technician submits a solution for a ticket.
        [HttpPost("tickets/{ticketId:int}/submit")]
        public async Task<IActionResult> SubmitSolution(
            int ticketId,
            [FromBody] SubmitSolutionDto dto)
        {
            try
            {
                string userId = GetCurrentUserId();

                var result = await _solutionReviewService
                    .SubmitSolutionAsync(ticketId, userId, dto);

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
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

        // Team Head approves or rejects a submitted solution.
        [HttpPost("tickets/{ticketId:int}/review")]
        public async Task<IActionResult> ReviewSolution(
            int ticketId,
            [FromBody] ReviewSolutionDto dto)
        {
            try
            {
                string userId = GetCurrentUserId();

                var result = await _solutionReviewService
                    .ReviewSolutionAsync(ticketId, userId, dto);

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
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

        // Get all solution reviews associated with a ticket.
        [HttpGet("tickets/{ticketId:int}")]
        public async Task<IActionResult> GetTicketReviews(int ticketId)
        {
            try
            {
                string userId = GetCurrentUserId();

                var result = await _solutionReviewService
                    .GetTicketReviewsAsync(ticketId, userId);

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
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

        // Get pending solution reviews assigned to the current Team Head.
        [HttpGet("team-head/pending")]
        public async Task<IActionResult> GetTeamHeadReviews()
        {
            try
            {
                string userId = GetCurrentUserId();

                var result = await _solutionReviewService
                    .GetTeamHeadReviewsAsync(userId);

                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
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

        private string GetCurrentUserId()
        {
            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                throw new UnauthorizedAccessException(
                    "Authenticated user ID was not found.");
            }

            return userId;
        }
    }
}
