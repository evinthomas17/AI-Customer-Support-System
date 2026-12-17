
using AITicket.Models.DTOs.Solutions;

namespace AITicket.Service.Interfaces
{
    public interface ISolutionReviewService
    {
        Task<SolutionReviewResponseDto> SubmitSolutionAsync(
            int ticketId,
            string technicianUserId,
            SubmitSolutionDto dto);

        Task<SolutionReviewResponseDto> ReviewSolutionAsync(
            int ticketId,
            string teamHeadUserId,
            ReviewSolutionDto dto);

        Task<IEnumerable<SolutionReviewResponseDto>> GetTicketReviewsAsync(
            int ticketId,
            string requesterUserId);

        Task<IEnumerable<SolutionReviewResponseDto>> GetTeamHeadReviewsAsync(
            string teamHeadUserId);
    }
}
