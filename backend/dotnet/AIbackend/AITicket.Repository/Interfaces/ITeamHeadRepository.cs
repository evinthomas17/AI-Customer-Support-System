using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface ITeamHeadRepository : IGenericRepository<TeamHead>
    {
        Task<TeamHead?> GetByUserIdAsync(string userId);

        Task<TeamHead?> GetTeamHeadWithDetailsAsync(int teamHeadId);

        Task<TeamHead?> GetTeamHeadByTeamIdAsync(int teamId);
    }
}