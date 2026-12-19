using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public AuditLogService(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task<IEnumerable<AuditLog>> GetAllAuditLogsAsync()
        {
            return await _auditLogRepository.GetAllAuditLogsAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(
            string userId)
        {
            return await _auditLogRepository.GetUserAuditLogsAsync(userId);
        }

        public async Task<IEnumerable<AuditLog>> GetEntityAuditLogsAsync(
            string entityName,
            string entityId)
        {
            return await _auditLogRepository.GetEntityAuditLogsAsync(
                entityName,
                entityId);
        }

        public async Task<AuditLog> CreateAuditLogAsync(AuditLog auditLog)
        {
            if (auditLog == null)
                throw new ArgumentNullException(nameof(auditLog));

            if (string.IsNullOrWhiteSpace(auditLog.UserId))
                throw new ArgumentException("User ID is required.");

            if (string.IsNullOrWhiteSpace(auditLog.Action))
                throw new ArgumentException("Action is required.");

            if (string.IsNullOrWhiteSpace(auditLog.EntityName))
                throw new ArgumentException("Entity name is required.");

            auditLog.CreatedAt = DateTime.UtcNow;

            await _auditLogRepository.AddAsync(auditLog);
            await _auditLogRepository.SaveChangesAsync();

            return auditLog;
        }
    }
}