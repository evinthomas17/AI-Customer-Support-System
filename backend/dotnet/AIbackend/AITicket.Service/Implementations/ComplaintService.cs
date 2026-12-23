
using AITicket.Data.Context;
using AITicket.Models.DTOs.Complaint;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;
using System.Text.Json;

namespace AITicket.Service.Implementations
{
    public class ComplaintService : IComplaintService
    {
        private readonly IComplaintRepository _complaintRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;
        private readonly ApplicationDbContext _context;

        public ComplaintService(
            IComplaintRepository complaintRepository,
            ICustomerRepository customerRepository,
            IProductRepository productRepository,
            ApplicationDbContext context)
        {
            _complaintRepository = complaintRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _context = context;
        }

        public async Task<ComplaintResponseDto> CreateComplaintAsync(
            string userId,
            CreateComplaintDto dto)
        {
            // Resolve the customer using the authenticated user's ID.
            var customer = await _customerRepository.GetByUserIdAsync(userId);

            if (customer == null)
            {
                throw new InvalidOperationException(
                    "Customer profile was not found.");
            }

            // Validate the selected product.
            var product = await _productRepository.GetByIdAsync(dto.ProductId);

            if (product == null || !product.IsActive)
            {
                throw new ArgumentException(
                    "The selected product does not exist or is inactive.");
            }

            var complaint = new Complaint
            {
                CustomerId = customer.CustomerId,
                ProductId = dto.ProductId,
                Subject = dto.Subject.Trim(),
                Description = dto.Description.Trim(),
                ModuleName = dto.ModuleName?.Trim(),
                ReportedAt = DateTime.UtcNow,
                IsProcessed = false,
                ProcessedAt = null
            };

            // Save complaint and outbox event atomically.
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // Add and save the complaint to generate its ID.
                await _complaintRepository.AddAsync(complaint);
                await _context.SaveChangesAsync();

                // Create the event payload using the generated complaint ID.
                var outboxEvent = new IntegrationOutbox
                {
                    EventType = "complaint.created",
                    ExternalEventId = $"complaint-{complaint.ComplaintId}",
                    Payload = JsonSerializer.Serialize(new
                    {
                        complaint_id = complaint.ComplaintId,
                        customer_id = customer.CustomerId
                    }),
                    Status = "Pending",
                    RetryCount = 0,
                    CreatedAt = DateTime.UtcNow
                };

                _context.IntegrationOutbox.Add(outboxEvent);

                await _context.SaveChangesAsync();

                // Commit both records together.
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            // Retrieve the saved complaint with related information.
            var savedComplaint =
                await _complaintRepository.GetComplaintWithDetailsAsync(
                    complaint.ComplaintId);

            if (savedComplaint == null)
            {
                throw new InvalidOperationException(
                    "The complaint was saved but could not be retrieved.");
            }

            return MapToDto(savedComplaint);
        }

        public async Task<ComplaintResponseDto?> GetComplaintByIdAsync(
            int complaintId,
            string userId)
        {
            var customer = await _customerRepository.GetByUserIdAsync(userId);

            if (customer == null)
            {
                return null;
            }

            var complaint =
                await _complaintRepository.GetComplaintWithDetailsAsync(
                    complaintId);

            if (complaint == null ||
                complaint.CustomerId != customer.CustomerId)
            {
                return null;
            }

            return MapToDto(complaint);
        }

        public async Task<IEnumerable<ComplaintResponseDto>>
            GetCustomerComplaintsAsync(string userId)
        {
            var customer = await _customerRepository.GetByUserIdAsync(userId);

            if (customer == null)
            {
                return Enumerable.Empty<ComplaintResponseDto>();
            }

            var complaints =
                await _complaintRepository.GetCustomerComplaintsAsync(
                    customer.CustomerId);

            return complaints.Select(MapToDto);
        }

        public async Task<ComplaintResponseDto?> UpdateComplaintAsync(
            int complaintId,
            string userId,
            UpdateComplaintDto dto)
        {
            var customer = await _customerRepository.GetByUserIdAsync(userId);

            if (customer == null)
            {
                return null;
            }

            var complaint =
                await _complaintRepository.GetComplaintWithDetailsAsync(
                    complaintId);

            if (complaint == null ||
                complaint.CustomerId != customer.CustomerId)
            {
                return null;
            }

            // Processed complaints cannot be edited by customers.
            if (complaint.IsProcessed)
            {
                throw new InvalidOperationException(
                    "A processed complaint cannot be updated.");
            }

            complaint.Subject = dto.Subject.Trim();
            complaint.Description = dto.Description.Trim();
            complaint.ModuleName = dto.ModuleName?.Trim();

            _complaintRepository.Update(complaint);
            await _complaintRepository.SaveChangesAsync();

            return MapToDto(complaint);
        }

        public async Task<IEnumerable<ComplaintResponseDto>>
            GetUnprocessedComplaintsAsync()
        {
            var complaints =
                await _complaintRepository.GetUnprocessedComplaintsAsync();

            return complaints.Select(MapToDto);
        }

        private static ComplaintResponseDto MapToDto(Complaint complaint)
        {
            return new ComplaintResponseDto
            {
                ComplaintId = complaint.ComplaintId,
                ProductId = complaint.ProductId,
                ProductName = complaint.Product?.ProductName ?? string.Empty,
                Subject = complaint.Subject,
                Description = complaint.Description,
                ModuleName = complaint.ModuleName,
                ReportedAt = complaint.ReportedAt,
                IsProcessed = complaint.IsProcessed,
                ProcessedAt = complaint.ProcessedAt,

                Attachments = complaint.Attachments?
                    .Select(attachment => new ComplaintAttachmentResponseDto
                    {
                        AttachmentId = attachment.AttachmentId,
                        FileName = attachment.FileName,
                        ContentType = attachment.ContentType,
                        FileSize = attachment.FileSize,
                        UploadedAt = attachment.UploadedAt
                    })
                    .ToList() ?? new List<ComplaintAttachmentResponseDto>()
            };
        }
    }
}
