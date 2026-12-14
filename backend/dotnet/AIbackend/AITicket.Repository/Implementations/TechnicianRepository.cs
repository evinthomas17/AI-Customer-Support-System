using AITicket.Data.Context;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AITicket.Repository.Implementations
{
    public class TechnicianRepository : GenericRepository<Technician>, ITechnicianRepository
    {
        public TechnicianRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<Technician?> GetByUserIdAsync(string userId)
        {
            return await _dbSet
                .Include(t => t.User)
                .Include(t => t.Team)
                .FirstOrDefaultAsync(t => t.UserId == userId);
        }

        public async Task<Technician?> GetTechnicianWithDetailsAsync(int technicianId)
        {
            return await _dbSet
                .Include(t => t.User)
                .Include(t => t.Team)
                    .ThenInclude(team => team.TeamHead)
                        .ThenInclude(head => head!.User)
                .FirstOrDefaultAsync(t => t.TechnicianId == technicianId);
        }

        public async Task<IEnumerable<Technician>> GetTechniciansByTeamAsync(int teamId)
        {
            return await _dbSet
                .Where(t => t.TeamId == teamId)
                .Include(t => t.User)
                .OrderBy(t => t.User.FullName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Technician>> GetAvailableTechniciansAsync(int teamId)
        {
            return await _dbSet
                .Where(t => t.TeamId == teamId && t.IsAvailable)
                .Include(t => t.User)
                .OrderBy(t => t.User.FullName)
                .ToListAsync();
        }
    }
}