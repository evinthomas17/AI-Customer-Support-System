using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface ITeamRepository : IGenericRepository<Team>
    {
        Task<Team?> GetByNameAsync(string teamName);

        Task<IEnumerable<Team>> GetActiveTeamsAsync();

        Task<Team?> GetTeamWithMembersAsync(int teamId);
    }
}