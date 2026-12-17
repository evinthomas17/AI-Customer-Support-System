
using AITicket.Models.DTOs.Technicians;

namespace AITicket.Service.Interfaces
{
    public interface ITechnicianService
    {
        Task<TechnicianResponseDto?> GetTechnicianByIdAsync(int technicianId);

        Task<TechnicianResponseDto?> GetTechnicianByUserIdAsync(string userId);

        Task<IEnumerable<TechnicianResponseDto>> GetTechniciansByTeamAsync(int teamId);

        Task<IEnumerable<TechnicianResponseDto>> GetAvailableTechniciansAsync(int teamId);

        Task<TechnicianResponseDto?> UpdateTechnicianAsync(
            int technicianId,
            UpdateTechnicianDto dto);

        Task<bool> UpdateTechnicianAvailabilityAsync(
            int technicianId,
            UpdateTechnicianAvailabilityDto dto);
    }
}
