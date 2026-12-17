
using AITicket.Models.DTOs.Technicians;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class TechnicianService : ITechnicianService
    {
        private readonly ITechnicianRepository _technicianRepository;
        private readonly ITeamRepository _teamRepository;

        public TechnicianService(
            ITechnicianRepository technicianRepository,
            ITeamRepository teamRepository)
        {
            _technicianRepository = technicianRepository;
            _teamRepository = teamRepository;
        }

        public async Task<TechnicianResponseDto?> GetTechnicianByIdAsync(
            int technicianId)
        {
            var technician =
                await _technicianRepository.GetTechnicianWithDetailsAsync(
                    technicianId);

            return technician == null ? null : MapToDto(technician);
        }

        public async Task<TechnicianResponseDto?> GetTechnicianByUserIdAsync(
            string userId)
        {
            var technician =
                await _technicianRepository.GetByUserIdAsync(userId);

            return technician == null ? null : MapToDto(technician);
        }

        public async Task<IEnumerable<TechnicianResponseDto>>
            GetTechniciansByTeamAsync(int teamId)
        {
            var technicians =
                await _technicianRepository.GetTechniciansByTeamAsync(teamId);

            return technicians.Select(MapToDto);
        }

        public async Task<IEnumerable<TechnicianResponseDto>>
            GetAvailableTechniciansAsync(int teamId)
        {
            var technicians =
                await _technicianRepository.GetAvailableTechniciansAsync(teamId);

            return technicians.Select(MapToDto);
        }

        public async Task<TechnicianResponseDto?> UpdateTechnicianAsync(
            int technicianId,
            UpdateTechnicianDto dto)
        {
            var technician =
                await _technicianRepository.GetTechnicianWithDetailsAsync(
                    technicianId);

            if (technician == null)
            {
                return null;
            }

            // Validate the new team if a TeamId is provided.
            if (dto.TeamId.HasValue)
            {
                var team = await _teamRepository.GetByIdAsync(dto.TeamId.Value);

                if (team == null || !team.IsActive)
                {
                    throw new ArgumentException(
                        "The selected team does not exist or is inactive.");
                }

                technician.TeamId = team.TeamId;
            }

            technician.Specialization = dto.Specialization;

            _technicianRepository.Update(technician);

            await _technicianRepository.SaveChangesAsync();

            // Reload details to ensure the response contains updated
            // User and Team information.
            var updatedTechnician =
                await _technicianRepository.GetTechnicianWithDetailsAsync(
                    technicianId);

            return updatedTechnician == null
                ? null
                : MapToDto(updatedTechnician);
        }

        public async Task<bool> UpdateTechnicianAvailabilityAsync(
            int technicianId,
            UpdateTechnicianAvailabilityDto dto)
        {
            var technician =
                await _technicianRepository.GetTechnicianWithDetailsAsync(
                    technicianId);

            if (technician == null)
            {
                return false;
            }

            technician.IsAvailable = dto.IsAvailable;

            _technicianRepository.Update(technician);

            await _technicianRepository.SaveChangesAsync();

            return true;
        }

        private static TechnicianResponseDto MapToDto(
            Technician technician)
        {
            return new TechnicianResponseDto
            {
                TechnicianId = technician.TechnicianId,
                UserId = technician.UserId,
                TechnicianName = technician.User?.FullName ?? string.Empty,
                Email = technician.User?.Email ?? string.Empty,
                Specialization = technician.Specialization,
                TeamId = technician.TeamId,
                TeamName = technician.Team?.TeamName ?? string.Empty,
                IsAvailable = technician.IsAvailable,
                JoinedAt = technician.JoinedAt
            };
        }
    }
}
