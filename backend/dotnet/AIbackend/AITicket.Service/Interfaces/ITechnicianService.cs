using AITicket.Models.DTOs.Technicians;

namespace AITicket.Service.Interfaces
{
    public interface ITechnicianService
    {
        Task<TechnicianResponseDto> CreateTechnicianAsync(
            string userId,
            int teamId,
            string? specialization);

        Task<TechnicianResponseDto?> GetTechnicianByIdAsync(
            int technicianId,
            string requesterUserId,
            bool isAdmin);

        Task<TechnicianResponseDto?> GetTechnicianByUserIdAsync(
            string userId,
            string requesterUserId,
            bool isAdmin);

        Task<IEnumerable<TechnicianResponseDto>> GetTechniciansByTeamAsync(
            int teamId,
            string requesterUserId,
            bool isAdmin);

        Task<IEnumerable<TechnicianResponseDto>> GetAvailableTechniciansAsync(
            int teamId,
            string requesterUserId,
            bool isAdmin);

        Task<TechnicianResponseDto?> UpdateTechnicianAsync(
            int technicianId,
            UpdateTechnicianDto dto);

        Task<bool> UpdateTechnicianAvailabilityAsync(
            int technicianId,
            UpdateTechnicianAvailabilityDto dto);
    }
}