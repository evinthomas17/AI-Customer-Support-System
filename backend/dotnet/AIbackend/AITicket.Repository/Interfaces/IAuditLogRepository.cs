using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface IAuditLogRepository : IGenericRepository<AuditLog>
    {
        Task<IEnumerable<AuditLog>> GetAllAuditLogsAsync();

        Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(
            string userId);

        Task<IEnumerable<AuditLog>> GetEntityAuditLogsAsync(
            string entityName,
            string entityId);
    }
}