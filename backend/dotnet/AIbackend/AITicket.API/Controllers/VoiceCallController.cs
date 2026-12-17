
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

        // Create a new voice call record.
        [HttpPost]
        public async Task<IActionResult> CreateVoiceCall(
            [FromBody] CreateVoiceCallDto dto)
        {
            try
            {
                var result = await _voiceCallService
                    .CreateVoiceCallAsync(dto);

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
        }

        // Update voice call status and recording details.
        [HttpPut("{voiceCallId:int}")]
        public async Task<IActionResult> UpdateVoiceCall(
            int voiceCallId,
            [FromBody] UpdateVoiceCallDto dto)
        {
            try
            {
                var result = await _voiceCallService
                    .UpdateVoiceCallAsync(voiceCallId, dto);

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
        }

        // Retrieve voice call by provider call ID.
        [HttpGet("provider/{providerCallId}")]
        public async Task<IActionResult> GetByProviderCallId(
            string providerCallId)
        {
            try
            {
                var result = await _voiceCallService
                    .GetByProviderCallIdAsync(providerCallId);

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
        }

        // Retrieve all voice calls associated with a complaint.
        [HttpGet("complaint/{complaintId:int}")]
        public async Task<IActionResult> GetComplaintVoiceCalls(
            int complaintId)
        {
            try
            {
                var result = await _voiceCallService
                    .GetComplaintVoiceCallsAsync(complaintId);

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
        }

        // Retrieve voice call with conversation messages.
        [HttpGet("{voiceCallId:int}/messages")]
        public async Task<IActionResult> GetVoiceCallWithMessages(
            int voiceCallId)
        {
            try
            {
                var result = await _voiceCallService
                    .GetVoiceCallWithMessagesAsync(voiceCallId);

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
        }
    }
}
