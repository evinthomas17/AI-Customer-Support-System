
using System.IO.Compression;
using AITicket.Data.Context;
using AITicket.Models.DTOs.Complaint;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AITicket.Service.Implementations
{
    public class ComplaintAttachmentService : IComplaintAttachmentService
    {
        private const long MaxFileSize = 10 * 1024 * 1024;

        private readonly ApplicationDbContext _context;
        private readonly IComplaintRepository _complaintRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<ComplaintAttachmentService> _logger;
        private readonly string _storagePath;

        private static readonly Dictionary<string, string> AllowedFileTypes =
            new(StringComparer.OrdinalIgnoreCase)
            {
                { ".jpg", "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".png", "image/png" },
                { ".pdf", "application/pdf" },
                { ".doc", "application/msword" },
                { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
                { ".mp4", "video/mp4" },
                { ".mov", "video/quicktime" }
            };

        public ComplaintAttachmentService(
            ApplicationDbContext context,
            IComplaintRepository complaintRepository,
            ICustomerRepository customerRepository,
            IWebHostEnvironment environment,
            IConfiguration configuration,
            ILogger<ComplaintAttachmentService> logger)
        {
            _context = context;
            _complaintRepository = complaintRepository;
            _customerRepository = customerRepository;
            _environment = environment;
            _logger = logger;

            string configuredPath =
                configuration["FileStorage:ComplaintAttachmentsPath"]
                ?? Path.Combine(
                    environment.ContentRootPath,
                    "App_Data",
                    "ComplaintAttachments");

            _storagePath = Path.GetFullPath(
                Path.IsPathRooted(configuredPath)
                    ? configuredPath
                    : Path.Combine(environment.ContentRootPath, configuredPath));

            EnsurePrivateStoragePath();
        }

        // UPLOAD ATTACHMENT
        public async Task<ComplaintAttachmentResponseDto> UploadAttachmentAsync(
            int complaintId,
            string userId,
            UploadComplaintAttachmentDto dto)
        {
            if (dto.File == null || dto.File.Length == 0)
                throw new ArgumentException("Please select a file.");

            if (dto.File.Length > MaxFileSize)
                throw new ArgumentException("Maximum file size is 10 MB.");

            var customer = await _customerRepository
                .GetByUserIdAsync(userId);

            if (customer == null)
                throw new UnauthorizedAccessException(
                    "Customer profile not found.");

            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(complaintId);

            if (complaint == null)
                throw new InvalidOperationException(
                    "Complaint not found.");

            if (complaint.CustomerId != customer.CustomerId)
                throw new UnauthorizedAccessException(
                    "You cannot upload attachments to this complaint.");

            if (complaint.IsProcessed)
                throw new InvalidOperationException(
                    "Attachments cannot be added to a processed complaint.");

            string originalFileName = GetSafeFileName(dto.File.FileName);
            string extension = Path.GetExtension(originalFileName);

            if (!AllowedFileTypes.TryGetValue(extension, out string? contentType))
                throw new ArgumentException("This file type is not allowed.");

            byte[] fileBytes;

            using (var memoryStream = new MemoryStream())
            {
                await dto.File.CopyToAsync(memoryStream);
                fileBytes = memoryStream.ToArray();
            }

            ValidateFileSignature(fileBytes, extension);

            Directory.CreateDirectory(_storagePath);

            string storedFileName =
                $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";

            string fullPath = GetSafeStorageFilePath(storedFileName);

            try
            {
                await using (var fileStream = new FileStream(
                    fullPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    81920,
                    FileOptions.Asynchronous))
                {
                    await fileStream.WriteAsync(fileBytes);
                }

                var attachment = new ComplaintAttachment
                {
                    ComplaintId = complaintId,
                    FileName = originalFileName,
                    FilePath = storedFileName,
                    ContentType = contentType,
                    FileSize = fileBytes.LongLength,
                    UploadedAt = DateTime.UtcNow
                };

                _context.ComplaintAttachments.Add(attachment);

                await _context.SaveChangesAsync();

                return MapToResponseDto(attachment);
            }
            catch
            {
                try
                {
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }
                catch (Exception cleanupException)
                {
                    _logger.LogError(
                        cleanupException,
                        "Could not clean up uploaded file {FileName}.",
                        storedFileName);
                }

                throw;
            }
        }

        // GET ATTACHMENTS FOR A COMPLAINT
        public async Task<IEnumerable<ComplaintAttachmentResponseDto>>
            GetComplaintAttachmentsAsync(int complaintId, string userId)
        {
            await VerifyComplaintOwnershipAsync(complaintId, userId);

            var attachments = await _context.ComplaintAttachments
                .Where(a => a.ComplaintId == complaintId)
                .OrderByDescending(a => a.UploadedAt)
                .ToListAsync();

            return attachments.Select(MapToResponseDto);
        }

        // DOWNLOAD ATTACHMENT
        public async Task<(Stream Stream, string ContentType, string FileName)?>
            DownloadAttachmentAsync(int attachmentId, string userId)
        {
            var attachment = await _context.ComplaintAttachments
                .Include(a => a.Complaint)
                .FirstOrDefaultAsync(a => a.AttachmentId == attachmentId);

            if (attachment == null)
                return null;

            await VerifyComplaintOwnershipAsync(
                attachment.ComplaintId,
                userId);

            string fullPath = GetSafeStorageFilePath(attachment.FilePath);

            if (!File.Exists(fullPath))
            {
                _logger.LogWarning(
                    "Attachment file is missing: {FilePath}",
                    fullPath);

                return null;
            }

            var stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                FileOptions.Asynchronous | FileOptions.SequentialScan);

            return (
                stream,
                attachment.ContentType,
                attachment.FileName
            );
        }

        // DELETE ATTACHMENT
        public async Task<bool> DeleteAttachmentAsync(
            int attachmentId,
            string userId)
        {
            var attachment = await _context.ComplaintAttachments
                .Include(a => a.Complaint)
                .FirstOrDefaultAsync(a => a.AttachmentId == attachmentId);

            if (attachment == null)
                return false;

            await VerifyComplaintOwnershipAsync(
                attachment.ComplaintId,
                userId);

            if (attachment.Complaint.IsProcessed)
                throw new InvalidOperationException(
                    "Attachments cannot be deleted from a processed complaint.");

            string fullPath = GetSafeStorageFilePath(attachment.FilePath);

            _context.ComplaintAttachments.Remove(attachment);

            await _context.SaveChangesAsync();

            try
            {
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Database record was deleted, but the physical attachment could not be deleted: {FilePath}",
                    fullPath);
            }

            return true;
        }

        // VERIFY CUSTOMER OWNERSHIP
        private async Task VerifyComplaintOwnershipAsync(
            int complaintId,
            string userId)
        {
            var customer = await _customerRepository
                .GetByUserIdAsync(userId);

            if (customer == null)
                throw new UnauthorizedAccessException(
                    "Customer profile not found.");

            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(complaintId);

            if (complaint == null)
                throw new InvalidOperationException(
                    "Complaint not found.");

            if (complaint.CustomerId != customer.CustomerId)
                throw new UnauthorizedAccessException(
                    "You do not have permission to access this complaint.");
        }

        // VALIDATE ACTUAL FILE CONTENT
        private static void ValidateFileSignature(
            byte[] fileBytes,
            string extension)
        {
            bool isValid = extension.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" =>
                    StartsWith(fileBytes, new byte[]
                    {
                        0xFF, 0xD8, 0xFF
                    }),

                ".png" =>
                    StartsWith(fileBytes, new byte[]
                    {
                        0x89, 0x50, 0x4E, 0x47,
                        0x0D, 0x0A, 0x1A, 0x0A
                    }),

                ".pdf" =>
                    StartsWith(fileBytes,
                        System.Text.Encoding.ASCII.GetBytes("%PDF-")),

                ".doc" =>
                    StartsWith(fileBytes, new byte[]
                    {
                        0xD0, 0xCF, 0x11, 0xE0,
                        0xA1, 0xB1, 0x1A, 0xE1
                    }),

                ".docx" => IsValidDocx(fileBytes),

                ".mp4" or ".mov" =>
                    fileBytes.Length >= 8 &&
                    System.Text.Encoding.ASCII.GetString(
                        fileBytes, 4, 4) == "ftyp",

                _ => false
            };

            if (!isValid)
                throw new ArgumentException(
                    "The uploaded file content does not match its file type.");
        }

        private static bool StartsWith(
            byte[] data,
            byte[] signature)
        {
            if (data.Length < signature.Length)
                return false;

            return data.Take(signature.Length)
                .SequenceEqual(signature);
        }

        private static bool IsValidDocx(byte[] fileBytes)
        {
            if (!StartsWith(fileBytes, new byte[]
                {
                    0x50, 0x4B, 0x03, 0x04
                }))
            {
                return false;
            }

            try
            {
                using var stream = new MemoryStream(fileBytes);
                using var archive = new ZipArchive(
                    stream,
                    ZipArchiveMode.Read);

                bool hasContentTypes = archive.GetEntry(
                    "[Content_Types].xml") != null;

                bool hasDocument = archive.GetEntry(
                    "word/document.xml") != null;

                long totalUncompressedSize = 0;

                foreach (var entry in archive.Entries)
                {
                    totalUncompressedSize += entry.Length;

                    if (totalUncompressedSize > 50 * 1024 * 1024)
                        return false;
                }

                return hasContentTypes && hasDocument;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        // SANITIZE ORIGINAL FILE NAME
        private static string GetSafeFileName(string fileName)
        {
            string normalized = fileName.Replace('\\', '/');
            string safeName = Path.GetFileName(normalized);

            safeName = new string(
                safeName.Where(c => !char.IsControl(c)).ToArray());

            if (string.IsNullOrWhiteSpace(safeName))
                throw new ArgumentException("Invalid file name.");

            return safeName;
        }

        // PREVENT PATH TRAVERSAL
        private string GetSafeStorageFilePath(string storedFileName)
        {
            if (string.IsNullOrWhiteSpace(storedFileName) ||
                storedFileName != Path.GetFileName(storedFileName))
            {
                throw new InvalidOperationException(
                    "Invalid attachment storage path.");
            }

            string fullPath = Path.GetFullPath(
                Path.Combine(_storagePath, storedFileName));

            string expectedPrefix =
                Path.TrimEndingDirectorySeparator(_storagePath)
                + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(
                expectedPrefix,
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Invalid attachment storage path.");
            }

            return fullPath;
        }

        // ENSURE FILES ARE NOT STORED IN WWWROOT
        private void EnsurePrivateStoragePath()
        {
            string webRoot = Path.GetFullPath(
                _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot"));

            webRoot = Path.TrimEndingDirectorySeparator(webRoot);

            string storage = Path.TrimEndingDirectorySeparator(_storagePath);

            bool isInsideWebRoot =
                storage.Equals(
                    webRoot,
                    StringComparison.OrdinalIgnoreCase)
                ||
                storage.StartsWith(
                    webRoot + Path.DirectorySeparatorChar,
                    StringComparison.OrdinalIgnoreCase);

            if (isInsideWebRoot)
            {
                throw new InvalidOperationException(
                    "Complaint attachment storage must be outside wwwroot.");
            }
        }

        // MAP ENTITY TO RESPONSE DTO
        private static ComplaintAttachmentResponseDto MapToResponseDto(
            ComplaintAttachment attachment)
        {
            return new ComplaintAttachmentResponseDto
            {
                AttachmentId = attachment.AttachmentId,
                FileName = attachment.FileName,
                ContentType = attachment.ContentType,
                FileSize = attachment.FileSize,
                UploadedAt = attachment.UploadedAt
            };
        }
    }
}
