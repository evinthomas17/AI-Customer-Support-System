
using AITicket.Data.Context;
using AITicket.Models.DTOs.TeamHead;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Service.Implementations
{
    public class TeamHeadService : ITeamHeadService
    {
        private readonly ITeamHeadRepository _teamHeadRepository;
        private readonly UserManager<User> _userManager;
        private readonly ApplicationDbContext _context;

        public TeamHeadService(
            ITeamHeadRepository teamHeadRepository,
            UserManager<User> userManager,
            ApplicationDbContext context)
        {
            _teamHeadRepository = teamHeadRepository;
            _userManager = userManager;
            _context = context;
        }

        public async Task<TeamHeadResponseDto> CreateTeamHeadAsync(
            CreateTeamHeadDto dto)
        {
            var user = await _userManager.FindByIdAsync(dto.UserId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (!user.IsActive)
                throw new InvalidOperationException("User account is inactive.");

            if (!await _userManager.IsInRoleAsync(user, "TeamHead"))
                throw new InvalidOperationException(
                    "User must have the TeamHead role.");

            if (user.TeamHead != null ||
                await _teamHeadRepository.GetByUserIdAsync(dto.UserId) != null)
                throw new InvalidOperationException(
                    "User is already assigned as a Team Head.");

            var team = await _context.Teams
                .FirstOrDefaultAsync(t => t.TeamId == dto.TeamId);

            if (team == null)
                throw new KeyNotFoundException("Team not found.");

            if (!team.IsActive)
                throw new InvalidOperationException("Team is inactive.");

            if (await _teamHeadRepository.GetTeamHeadByTeamIdAsync(dto.TeamId) != null)
                throw new InvalidOperationException(
                    "This team already has a Team Head.");

            var teamHead = new TeamHead
            {
                UserId = dto.UserId,
                TeamId = dto.TeamId,
                AssignedAt = DateTime.UtcNow
            };

            await _teamHeadRepository.AddAsync(teamHead);
            await _teamHeadRepository.SaveChangesAsync();

            var created = await _teamHeadRepository
                .GetTeamHeadWithDetailsAsync(teamHead.TeamHeadId);

            return MapToDto(created!);
        }

        public async Task<TeamHeadResponseDto?> GetTeamHeadByIdAsync(
            int teamHeadId)
        {
            var teamHead = await _teamHeadRepository
                .GetTeamHeadWithDetailsAsync(teamHeadId);

            return teamHead == null ? null : MapToDto(teamHead);
        }

        public async Task<TeamHeadResponseDto?> GetTeamHeadByUserIdAsync(
            string userId)
        {
            var teamHead = await _teamHeadRepository.GetByUserIdAsync(userId);

            return teamHead == null ? null : MapToDto(teamHead);
        }

        public async Task<TeamHeadResponseDto?> GetTeamHeadByTeamIdAsync(
            int teamId)
        {
            var teamHead = await _teamHeadRepository
                .GetTeamHeadByTeamIdAsync(teamId);

            return teamHead == null ? null : MapToDto(teamHead);
        }

        public async Task<TeamHeadResponseDto?> UpdateTeamHeadAsync(
            int teamHeadId,
            UpdateTeamHeadDto dto)
        {
            var teamHead = await _teamHeadRepository
                .GetTeamHeadWithDetailsAsync(teamHeadId);

            if (teamHead == null)
                return null;

            var team = await _context.Teams
                .FirstOrDefaultAsync(t => t.TeamId == dto.TeamId);

            if (team == null)
                throw new KeyNotFoundException("Team not found.");

            if (!team.IsActive)
                throw new InvalidOperationException("Team is inactive.");

            var existingHead = await _teamHeadRepository
                .GetTeamHeadByTeamIdAsync(dto.TeamId);

            if (existingHead != null &&
                existingHead.TeamHeadId != teamHeadId)
                throw new InvalidOperationException(
                    "This team already has a Team Head.");

            teamHead.TeamId = dto.TeamId;

            _teamHeadRepository.Update(teamHead);
            await _teamHeadRepository.SaveChangesAsync();

            var updated = await _teamHeadRepository
                .GetTeamHeadWithDetailsAsync(teamHeadId);

            return updated == null ? null : MapToDto(updated);
        }

        public async Task<bool> RemoveTeamHeadAsync(int teamHeadId)
        {
            var teamHead = await _teamHeadRepository.GetByIdAsync(teamHeadId);

            if (teamHead == null)
                return false;

            _teamHeadRepository.Delete(teamHead);
            await _teamHeadRepository.SaveChangesAsync();

            return true;
        }

        private static TeamHeadResponseDto MapToDto(TeamHead teamHead)
        {
            return new TeamHeadResponseDto
            {
                TeamHeadId = teamHead.TeamHeadId,
                UserId = teamHead.UserId,
                FullName = teamHead.User.FullName,
                Email = teamHead.User.Email ?? string.Empty,
                TeamId = teamHead.TeamId,
                TeamName = teamHead.Team.TeamName,
                AssignedAt = teamHead.AssignedAt
            };
        }
    }
}
