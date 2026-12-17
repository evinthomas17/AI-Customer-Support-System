
using AITicket.Models.DTOs.Ticket;

namespace AITicket.Service.Interfaces
{
    public interface ITicketService
    {
        Task<TicketResponseDto> CreateTicketFromComplaintAsync(
            int complaintId,
            int teamId,
            string changedByUserId);

        Task<TicketResponseDto?> GetTicketByIdAsync(int ticketId);

        Task<IEnumerable<TicketResponseDto>> GetTicketsByStatusAsync(
            string status);

        Task<IEnumerable<TicketResponseDto>> GetTeamTicketsAsync(
            int teamId);

        Task<IEnumerable<TicketResponseDto>> GetTechnicianTicketsAsync(
            int technicianId);

        Task<bool> UpdateTicketStatusAsync(
            int ticketId,
            string changedByUserId,
            UpdateTicketStatusDto dto);
    }
}
