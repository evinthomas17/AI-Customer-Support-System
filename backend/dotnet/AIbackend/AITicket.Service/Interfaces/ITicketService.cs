
using AITicket.Models.DTOs.Ticket;

namespace AITicket.Service.Interfaces
{
    public interface ITicketService
    {
        Task<TicketResponseDto> CreateTicketFromComplaintAsync(
            int complaintId,
            int teamId,
            string changedByUserId);

        Task<TicketResponseDto?> GetTicketByIdAsync(
            int ticketId,
            string requesterUserId,
            bool isAdmin,
            bool isTeamHead,
            bool isTechnician,
            bool isCustomer);

        Task<IEnumerable<TicketResponseDto>> GetCustomerTicketsAsync(
            string customerUserId);

        Task<IEnumerable<TicketResponseDto>> GetTicketsByStatusAsync(
            string status);

        Task<IEnumerable<TicketResponseDto>> GetTeamTicketsAsync(
            int teamId,
            string requesterUserId,
            bool isAdmin,
            bool isTeamHead);

        Task<IEnumerable<TicketResponseDto>> GetTechnicianTicketsAsync(
            int technicianId,
            string requesterUserId,
            bool isAdmin,
            bool isTeamHead,
            bool isTechnician);

        Task<bool> UpdateTicketStatusAsync(
            int ticketId,
            string changedByUserId,
            bool isAdmin,
            bool isTeamHead,
            bool isTechnician,
            UpdateTicketStatusDto dto);
    }
}
