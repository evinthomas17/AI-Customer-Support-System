
using System.Security.Claims;
using AITicket.Models.DTOs.Complaint;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ComplaintController : ControllerBase
    {
        private readonly IComplaintService _complaintService;

        public ComplaintController(IComplaintService complaintService)
        {
            _complaintService = complaintService;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID was not found.");
        }

        // POST: api/Complaint
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateComplaint(
            [FromBody] CreateComplaintDto dto)
        {
            try
            {
                var complaint =
                    await _complaintService.CreateComplaintAsync(
                        GetCurrentUserId(), dto);

                return CreatedAtAction(
                    nameof(GetComplaintById),
                    new { complaintId = complaint.ComplaintId },
                    complaint);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/Complaint/{complaintId}
        [HttpGet("{complaintId:int}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetComplaintById(int complaintId)
        {
            var complaint =
                await _complaintService.GetComplaintByIdAsync(
                    complaintId, GetCurrentUserId());

            if (complaint == null)
                return NotFound(new { message = "Complaint not found." });

            return Ok(complaint);
        }

        // GET: api/Complaint/my-complaints
        [HttpGet("my-complaints")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetCustomerComplaints()
        {
            var complaints =
                await _complaintService.GetCustomerComplaintsAsync(
                    GetCurrentUserId());

            return Ok(complaints);
        }

        // PUT: api/Complaint/{complaintId}
        [HttpPut("{complaintId:int}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UpdateComplaint(
            int complaintId,
            [FromBody] UpdateComplaintDto dto)
        {
            try
            {
                var complaint =
                    await _complaintService.UpdateComplaintAsync(
                        complaintId, GetCurrentUserId(), dto);

                if (complaint == null)
                    return NotFound(new { message = "Complaint not found." });

                return Ok(complaint);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/Complaint/unprocessed
        [HttpGet("unprocessed")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUnprocessedComplaints()
        {
            var complaints =
                await _complaintService.GetUnprocessedComplaintsAsync();

            return Ok(complaints);
        }
    }
}
