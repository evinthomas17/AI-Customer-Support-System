using AITicket.Models.DTOs.Team;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository _teamRepository;

        public TeamService(ITeamRepository teamRepository)
        {
            _teamRepository = teamRepository;
        }

        public async Task<TeamResponseDto> CreateTeamAsync(CreateTeamDto dto)
        {
            string teamName = dto.TeamName.Trim();

            var existingTeam = await _teamRepository.GetByNameAsync(teamName);

            if (existingTeam != null)
                throw new InvalidOperationException("A team with this name already exists.");

            var team = new Team
            {
                TeamName = teamName,
                Description = dto.Description?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _teamRepository.AddAsync(team);
            await _teamRepository.SaveChangesAsync();

            return MapToDto(team);
        }

        public async Task<TeamResponseDto?> GetTeamByIdAsync(int teamId)
        {
            var team = await _teamRepository.GetByIdAsync(teamId);

            return team == null ? null : MapToDto(team);
        }

        public async Task<IEnumerable<TeamResponseDto>> GetAllTeamsAsync()
        {
            var teams = await _teamRepository.GetAllAsync();

            return teams.Select(MapToDto);
        }

        public async Task<IEnumerable<TeamResponseDto>> GetActiveTeamsAsync()
        {
            var teams = await _teamRepository.GetActiveTeamsAsync();

            return teams.Select(MapToDto);
        }

        public async Task<TeamResponseDto?> UpdateTeamAsync(
            int teamId,
            UpdateTeamDto dto)
        {
            var team = await _teamRepository.GetByIdAsync(teamId);

            if (team == null)
                return null;

            string teamName = dto.TeamName.Trim();

            var existingTeam = await _teamRepository.GetByNameAsync(teamName);

            if (existingTeam != null && existingTeam.TeamId != teamId)
                throw new InvalidOperationException("A team with this name already exists.");

            team.TeamName = teamName;
            team.Description = dto.Description?.Trim();

            _teamRepository.Update(team);
            await _teamRepository.SaveChangesAsync();

            return MapToDto(team);
        }

        public async Task<bool> DeactivateTeamAsync(int teamId)
        {
            var team = await _teamRepository.GetByIdAsync(teamId);

            if (team == null)
                return false;

            team.IsActive = false;

            _teamRepository.Update(team);
            await _teamRepository.SaveChangesAsync();

            return true;
        }

        private static TeamResponseDto MapToDto(Team team)
        {
            return new TeamResponseDto
            {
                TeamId = team.TeamId,
                TeamName = team.TeamName,
                Description = team.Description,
                IsActive = team.IsActive,
                CreatedAt = team.CreatedAt
            };
        }
    }
}