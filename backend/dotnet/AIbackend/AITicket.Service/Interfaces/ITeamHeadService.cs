
using AITicket.Models.DTOs.TeamHead;

namespace AITicket.Service.Interfaces
{
    public interface ITeamHeadService
    {
        Task<TeamHeadResponseDto> CreateTeamHeadAsync(CreateTeamHeadDto dto);

        Task<TeamHeadResponseDto?> GetTeamHeadByIdAsync(int teamHeadId);

        Task<TeamHeadResponseDto?> GetTeamHeadByUserIdAsync(string userId);

        Task<TeamHeadResponseDto?> GetTeamHeadByTeamIdAsync(int teamId);

        Task<TeamHeadResponseDto?> UpdateTeamHeadAsync(
            int teamHeadId,
            UpdateTeamHeadDto dto);

        Task<bool> RemoveTeamHeadAsync(int teamHeadId);
    }
}
