using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class TeamRepository : GenericRepository<Team>, ITeamRepository
    {
        public TeamRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<Team?> GetByNameAsync(string teamName)
        {
            return await _dbSet
                .FirstOrDefaultAsync(t => t.TeamName == teamName);
        }

        public async Task<IEnumerable<Team>> GetActiveTeamsAsync()
        {
            return await _dbSet
                .Where(t => t.IsActive)
                .ToListAsync();
        }

        public async Task<Team?> GetTeamWithMembersAsync(int teamId)
        {
            return await _dbSet
                .Include(t => t.TeamHead)
                    .ThenInclude(th => th!.User)
                .Include(t => t.Technicians)
                    .ThenInclude(tech => tech.User)
                .FirstOrDefaultAsync(t => t.TeamId == teamId);
        }
    }
}