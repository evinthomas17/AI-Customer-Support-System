using AITicket.Models.DTOs.Team;

namespace AITicket.Service.Interfaces
{
    public interface ITeamService
    {
        Task<TeamResponseDto> CreateTeamAsync(CreateTeamDto dto);

        Task<TeamResponseDto?> GetTeamByIdAsync(int teamId);

        Task<IEnumerable<TeamResponseDto>> GetAllTeamsAsync();

        Task<IEnumerable<TeamResponseDto>> GetActiveTeamsAsync();

        Task<TeamResponseDto?> UpdateTeamAsync(int teamId, UpdateTeamDto dto);

        Task<bool> DeactivateTeamAsync(int teamId);
    }
}