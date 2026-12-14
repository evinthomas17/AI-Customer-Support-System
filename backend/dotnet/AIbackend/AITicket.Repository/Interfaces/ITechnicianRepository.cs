using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface ITechnicianRepository : IGenericRepository<Technician>
    {
        Task<Technician?> GetByUserIdAsync(string userId);

        Task<Technician?> GetTechnicianWithDetailsAsync(int technicianId);

        Task<IEnumerable<Technician>> GetTechniciansByTeamAsync(int teamId);

        Task<IEnumerable<Technician>> GetAvailableTechniciansAsync(int teamId);
    }
}