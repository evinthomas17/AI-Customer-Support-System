
using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class TeamHeadRepository
        : GenericRepository<TeamHead>, ITeamHeadRepository
    {
        public TeamHeadRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<TeamHead?> GetByUserIdAsync(string userId)
        {
            return await _dbSet
                .Include(h => h.User)
                .Include(h => h.Team)
                .FirstOrDefaultAsync(h => h.UserId == userId);
        }

        public async Task<TeamHead?> GetTeamHeadWithDetailsAsync(
            int teamHeadId)
        {
            return await _dbSet
                .Include(h => h.User)
                .Include(h => h.Team)
                    .ThenInclude(team => team.Technicians)
                        .ThenInclude(technician => technician.User)
                .FirstOrDefaultAsync(h => h.TeamHeadId == teamHeadId);
        }

        public async Task<TeamHead?> GetTeamHeadByTeamIdAsync(int teamId)
        {
            return await _dbSet
                .Include(h => h.User)
                .Include(h => h.Team)
                .FirstOrDefaultAsync(h => h.TeamId == teamId);
        }
    }
}
