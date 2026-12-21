using AITicket.Models.DTOs.Technicians;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AITicket.Service.Implementations
{
    public class TechnicianService : ITechnicianService
    {
        private readonly ITechnicianRepository _technicianRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly ITeamHeadRepository _teamHeadRepository;
        private readonly UserManager<User> _userManager;

        public TechnicianService(
            ITechnicianRepository technicianRepository,
            ITeamRepository teamRepository,
            ITeamHeadRepository teamHeadRepository,
            UserManager<User> userManager)
        {
            _technicianRepository = technicianRepository;
            _teamRepository = teamRepository;
            _teamHeadRepository = teamHeadRepository;
            _userManager = userManager;
        }

        public async Task<TechnicianResponseDto> CreateTechnicianAsync(
            string userId,
            int teamId,
            string? specialization)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (!user.IsActive)
                throw new InvalidOperationException(
                    "User account is inactive.");

            if (!await _userManager.IsInRoleAsync(user, "Technician"))
                throw new InvalidOperationException(
                    "User must have the Technician role.");

            if (await _technicianRepository.GetByUserIdAsync(userId) != null)
                throw new InvalidOperationException(
                    "User is already assigned as a Technician.");

            var team = await _teamRepository.GetByIdAsync(teamId);

            if (team == null)
                throw new KeyNotFoundException("Team not found.");

            if (!team.IsActive)
                throw new InvalidOperationException("Team is inactive.");

            var technician = new Technician
            {
                UserId = userId,
                TeamId = teamId,
                Specialization = specialization,
                IsAvailable = true,
                JoinedAt = DateTime.UtcNow
            };

            await _technicianRepository.AddAsync(technician);
            await _technicianRepository.SaveChangesAsync();

            var created = await _technicianRepository
                .GetTechnicianWithDetailsAsync(technician.TechnicianId);

            if (created == null)
                throw new InvalidOperationException(
                    "Technician was created but could not be retrieved.");

            return MapToDto(created);
        }

        public async Task<TechnicianResponseDto?> GetTechnicianByIdAsync(
            int technicianId,
            string requesterUserId,
            bool isAdmin)
        {
            var technician =
                await _technicianRepository.GetTechnicianWithDetailsAsync(
                    technicianId);

            if (technician == null)
                return null;

            await EnsureTeamAccessAsync(
                technician.TeamId, requesterUserId, isAdmin);

            return MapToDto(technician);
        }

        public async Task<TechnicianResponseDto?> GetTechnicianByUserIdAsync(
            string userId,
            string requesterUserId,
            bool isAdmin)
        {
            var technician =
                await _technicianRepository.GetByUserIdAsync(userId);

            if (technician == null)
                return null;

            await EnsureTeamAccessAsync(
                technician.TeamId, requesterUserId, isAdmin);

            return MapToDto(technician);
        }

        public async Task<IEnumerable<TechnicianResponseDto>>
            GetTechniciansByTeamAsync(
                int teamId,
                string requesterUserId,
                bool isAdmin)
        {
            await EnsureTeamAccessAsync(teamId, requesterUserId, isAdmin);

            var technicians =
                await _technicianRepository.GetTechniciansByTeamAsync(teamId);

            return technicians.Select(MapToDto);
        }

        public async Task<IEnumerable<TechnicianResponseDto>>
            GetAvailableTechniciansAsync(
                int teamId,
                string requesterUserId,
                bool isAdmin)
        {
            await EnsureTeamAccessAsync(teamId, requesterUserId, isAdmin);

            var technicians =
                await _technicianRepository.GetAvailableTechniciansAsync(teamId);

            return technicians.Select(MapToDto);
        }

        private async Task EnsureTeamAccessAsync(
            int teamId,
            string requesterUserId,
            bool isAdmin)
        {
            if (isAdmin)
                return;

            var teamHead = await _teamHeadRepository
                .GetByUserIdAsync(requesterUserId);

            if (teamHead?.TeamId == teamId)
                return;

            var technician = await _technicianRepository
                .GetByUserIdAsync(requesterUserId);

            if (technician?.TeamId == teamId)
                return;

            throw new UnauthorizedAccessException(
                "You are not authorized to view technicians for this team.");
        }

        public async Task<TechnicianResponseDto?> UpdateTechnicianAsync(
            int technicianId,
            UpdateTechnicianDto dto)
        {
            var technician =
                await _technicianRepository.GetTechnicianWithDetailsAsync(
                    technicianId);

            if (technician == null)
                return null;

            if (dto.TeamId.HasValue)
            {
                var team = await _teamRepository.GetByIdAsync(dto.TeamId.Value);

                if (team == null || !team.IsActive)
                    throw new ArgumentException(
                        "The selected team does not exist or is inactive.");

                technician.TeamId = team.TeamId;
            }

            technician.Specialization = dto.Specialization;

            _technicianRepository.Update(technician);
            await _technicianRepository.SaveChangesAsync();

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
                return false;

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