
using AITicket.Models.DTOs.Assignments;
using AITicket.Models.DTOs.Ticket;

namespace AITicket.Service.Interfaces
{
    public interface ITicketAssignmentService
    {
        Task<TicketAssignmentResponseDto> AssignTicketAsync(
            int ticketId,
            string teamHeadUserId,
            CreateTicketAssignmentDto dto);

        Task<TicketAssignmentResponseDto> ReassignTicketAsync(
            int ticketId,
            string teamHeadUserId,
            TicketAssignmentRequestDto dto);

        Task<IEnumerable<TicketAssignmentResponseDto>>
            GetTicketAssignmentsAsync(
                int ticketId,
                string requesterUserId,
                bool isAdmin,
                bool isTeamHead,
                bool isTechnician);

        Task<IEnumerable<TicketAssignmentResponseDto>>
            GetTechnicianAssignmentsAsync(
                int technicianId,
                string requesterUserId,
                bool isAdmin,
                bool isTeamHead,
                bool isTechnician);
    }
}
