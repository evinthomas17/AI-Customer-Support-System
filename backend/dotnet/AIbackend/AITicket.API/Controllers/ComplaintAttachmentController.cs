
using System.Security.Claims;
using AITicket.Models.DTOs.Complaint;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AITicket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Customer")]
    public class ComplaintAttachmentController : ControllerBase
    {
        private readonly IComplaintAttachmentService _attachmentService;

        public ComplaintAttachmentController(
            IComplaintAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        // UPLOAD ATTACHMENT
        [HttpPost("complaints/{complaintId:int}")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(11 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 11 * 1024 * 1024)]
        public async Task<IActionResult> UploadAttachment(
            int complaintId,
            [FromForm] UploadComplaintAttachmentDto dto)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var result = await _attachmentService.UploadAttachmentAsync(
                    complaintId,
                    userId,
                    dto);

                return Ok(new
                {
                    message = "Attachment uploaded successfully.",
                    attachment = result
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // GET ATTACHMENTS FOR A COMPLAINT
        [HttpGet("complaints/{complaintId:int}")]
        public async Task<IActionResult> GetComplaintAttachments(
            int complaintId)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var attachments =
                    await _attachmentService.GetComplaintAttachmentsAsync(
                        complaintId,
                        userId);

                return Ok(attachments);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DOWNLOAD ATTACHMENT
        [HttpGet("{attachmentId:int}/download")]
        public async Task<IActionResult> DownloadAttachment(
            int attachmentId)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var result =
                    await _attachmentService.DownloadAttachmentAsync(
                        attachmentId,
                        userId);

                if (result == null)
                    return NotFound(new
                    {
                        message = "Attachment not found."
                    });

                return File(
                    result.Value.Stream,
                    result.Value.ContentType,
                    result.Value.FileName);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE ATTACHMENT
        [HttpDelete("{attachmentId:int}")]
        public async Task<IActionResult> DeleteAttachment(
            int attachmentId)
        {
            try
            {
                string? userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                bool deleted =
                    await _attachmentService.DeleteAttachmentAsync(
                        attachmentId,
                        userId);

                if (!deleted)
                    return NotFound(new
                    {
                        message = "Attachment not found."
                    });

                return Ok(new
                {
                    message = "Attachment deleted successfully."
                });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
