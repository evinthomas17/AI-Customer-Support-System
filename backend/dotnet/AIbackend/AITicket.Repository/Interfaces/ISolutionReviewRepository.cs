
using AITicket.Models.Entities;

namespace AITicket.Repository.Interfaces
{
    public interface ISolutionReviewRepository
        : IGenericRepository<SolutionReview>
    {
        Task<IEnumerable<SolutionReview>> GetTicketReviewsAsync(
            int ticketId);

        Task<IEnumerable<SolutionReview>> GetTeamHeadReviewsAsync(
            int teamHeadId);

        Task<SolutionReview?> GetLatestReviewAsync(
            int ticketId);
    }
}
