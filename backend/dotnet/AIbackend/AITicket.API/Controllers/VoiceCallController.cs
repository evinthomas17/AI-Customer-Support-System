
using System.Security.Claims;
using AITicket.Models.DTOs.VoiceCalls;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VoiceCallController : ControllerBase
    {
        private readonly IVoiceCallService _voiceCallService;

        public VoiceCallController(IVoiceCallService voiceCallService)
        {
            _voiceCallService = voiceCallService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID was not found.");
        }

        // Create a new voice call record.
        [HttpPost]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> CreateVoiceCall(
            [FromBody] CreateVoiceCallDto dto)
        {
            try
            {
                var result = await _voiceCallService
                    .CreateVoiceCallAsync(
                        dto,
                        GetCurrentUserId(),
                        User.IsInRole("Admin"));

                return CreatedAtAction(
                    nameof(GetVoiceCallWithMessages),
                    new { voiceCallId = result.VoiceCallId },
                    result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // Update voice call status and recording details.
        [HttpPut("{voiceCallId:int}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> UpdateVoiceCall(
            int voiceCallId,
            [FromBody] UpdateVoiceCallDto dto)
        {
            try
            {
                var result = await _voiceCallService
                    .UpdateVoiceCallAsync(
                        voiceCallId,
                        dto,
                        GetCurrentUserId(),
                        User.IsInRole("Admin"));

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // Retrieve voice call by provider call ID.
        [HttpGet("provider/{providerCallId}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetByProviderCallId(
            string providerCallId)
        {
            try
            {
                var result = await _voiceCallService
                    .GetByProviderCallIdAsync(
                        providerCallId,
                        GetCurrentUserId(),
                        User.IsInRole("Admin"));

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // Retrieve all voice calls associated with a complaint.
        [HttpGet("complaint/{complaintId:int}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetComplaintVoiceCalls(
            int complaintId)
        {
            try
            {
                var result = await _voiceCallService
                    .GetComplaintVoiceCallsAsync(
                        complaintId,
                        GetCurrentUserId(),
                        User.IsInRole("Admin"));

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // Retrieve voice call with conversation messages.
        [HttpGet("{voiceCallId:int}/messages")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetVoiceCallWithMessages(
            int voiceCallId)
        {
            try
            {
                var result = await _voiceCallService
                    .GetVoiceCallWithMessagesAsync(
                        voiceCallId,
                        GetCurrentUserId(),
                        User.IsInRole("Admin"));

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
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
