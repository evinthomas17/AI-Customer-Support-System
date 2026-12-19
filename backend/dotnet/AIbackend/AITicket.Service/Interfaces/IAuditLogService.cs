using AITicket.Models.Entities;

namespace AITicket.Service.Interfaces
{
    public interface IAuditLogService
    {
        Task<IEnumerable<AuditLog>> GetAllAuditLogsAsync();

        Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(
            string userId);

        Task<IEnumerable<AuditLog>> GetEntityAuditLogsAsync(
            string entityName,
            string entityId);

        Task<AuditLog> CreateAuditLogAsync(AuditLog auditLog);
    }
}