
using AITicket.Models.DTOs.Ticket;
using AITicket.Models.Entities;
using AITicket.Repository.Interfaces;
using AITicket.Service.Interfaces;

namespace AITicket.Service.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IComplaintRepository _complaintRepository;
        private readonly ITeamRepository _teamRepository;
        private readonly ITeamHeadRepository _teamHeadRepository;
        private readonly ITechnicianRepository _technicianRepository;
        private readonly IGenericRepository<TicketHistory> _historyRepository;

        public TicketService(
            ITicketRepository ticketRepository,
            IComplaintRepository complaintRepository,
            ITeamRepository teamRepository,
            ITeamHeadRepository teamHeadRepository,
            ITechnicianRepository technicianRepository,
            IGenericRepository<TicketHistory> historyRepository)
        {
            _ticketRepository = ticketRepository;
            _complaintRepository = complaintRepository;
            _teamRepository = teamRepository;
            _teamHeadRepository = teamHeadRepository;
            _technicianRepository = technicianRepository;
            _historyRepository = historyRepository;
        }

        // Create a ticket after AI complaint processing.
        public async Task<TicketResponseDto> CreateTicketFromComplaintAsync(
            int complaintId,
            int teamId,
            string changedByUserId)
        {
            var complaint = await _complaintRepository
                .GetComplaintWithDetailsAsync(complaintId);

            if (complaint == null)
            {
                throw new KeyNotFoundException("Complaint not found.");
            }

            if (complaint.ComplaintSummary == null)
            {
                throw new InvalidOperationException(
                    "The AI complaint summary has not been generated.");
            }

            var existingTicket = await _ticketRepository
                .GetByComplaintIdAsync(complaintId);

            if (existingTicket != null)
            {
                throw new InvalidOperationException(
                    "A ticket has already been created for this complaint.");
            }

            // Validate the team selected by trusted backend routing.
            var team = await _teamRepository.GetByIdAsync(teamId);

            if (team == null || !team.IsActive)
            {
                throw new InvalidOperationException(
                    "The selected support team does not exist or is inactive.");
            }

            var now = DateTime.UtcNow;

            var ticket = new Ticket
            {
                ComplaintId = complaintId,
                TeamId = teamId,
                TicketNumber = GenerateTicketNumber(),
                Title = complaint.Subject,
                Description =
                    complaint.ComplaintSummary.IssueSummary
                    ?? complaint.Description,
                Priority =
                    complaint.ComplaintSummary.Priority ?? "Medium",
                Status = "Open",
                CreatedAt = now
            };

            await _ticketRepository.AddAsync(ticket);
            await _ticketRepository.SaveChangesAsync();

            // Record initial ticket status.
            var history = new TicketHistory
            {
                TicketId = ticket.TicketId,
                PreviousStatus = string.Empty,
                NewStatus = "Open",
                ChangedByUserId = changedByUserId,
                Remarks = "Ticket created from customer complaint.",
                ChangedAt = now
            };

            await _historyRepository.AddAsync(history);
            await _historyRepository.SaveChangesAsync();

            var createdTicket = await _ticketRepository
                .GetTicketWithDetailsAsync(ticket.TicketId);

            if (createdTicket == null)
            {
                throw new InvalidOperationException(
                    "The ticket was created but could not be retrieved.");
            }

            return MapToDto(createdTicket);
        }

        public async Task<TicketResponseDto?> GetTicketByIdAsync(
            int ticketId,
            string requesterUserId,
            bool isAdmin,
            bool isTeamHead,
            bool isTechnician,
            bool isCustomer)
        {
            var ticket = await _ticketRepository
                .GetTicketWithDetailsAsync(ticketId);

            if (ticket == null)
                return null;

            await EnsureTicketReadAccessAsync(
                ticket,
                requesterUserId,
                isAdmin,
                isTeamHead,
                isTechnician,
                isCustomer);

            return MapToDto(ticket);
        }

        public async Task<IEnumerable<TicketResponseDto>>
            GetCustomerTicketsAsync(string customerUserId)
        {
            var tickets = await _ticketRepository
                .GetCustomerTicketsAsync(customerUserId);

            return tickets.Select(MapToDto);
        }

        public async Task<IEnumerable<TicketResponseDto>>
            GetTicketsByStatusAsync(string status)
        {
            var tickets = await _ticketRepository
                .GetTicketsByStatusAsync(status);

            return tickets.Select(MapToDto);
        }

        public async Task<IEnumerable<TicketResponseDto>>
            GetTeamTicketsAsync(
                int teamId,
                string requesterUserId,
                bool isAdmin,
                bool isTeamHead)
        {
            if (!isAdmin)
            {
                var teamHead = await _teamHeadRepository
                    .GetByUserIdAsync(requesterUserId);

                if (!isTeamHead || teamHead?.TeamId != teamId)
                {
                    throw new UnauthorizedAccessException(
                        "You can only view tickets for your own team.");
                }
            }

            var tickets = await _ticketRepository
                .GetTeamTicketsAsync(teamId);

            return tickets.Select(MapToDto);
        }

        public async Task<IEnumerable<TicketResponseDto>>
            GetTechnicianTicketsAsync(
                int technicianId,
                string requesterUserId,
                bool isAdmin,
                bool isTeamHead,
                bool isTechnician)
        {
            var technician = await _technicianRepository
                .GetTechnicianWithDetailsAsync(technicianId);

            if (technician == null)
                throw new KeyNotFoundException("Technician not found.");

            if (!isAdmin)
            {
                if (isTeamHead)
                {
                    var teamHead = await _teamHeadRepository
                        .GetByUserIdAsync(requesterUserId);

                    if (teamHead?.TeamId != technician.TeamId)
                    {
                        throw new UnauthorizedAccessException(
                            "You can only view tickets for technicians in your team.");
                    }
                }
                else if (isTechnician)
                {
                    var requester = await _technicianRepository
                        .GetByUserIdAsync(requesterUserId);

                    if (requester?.TechnicianId != technicianId)
                    {
                        throw new UnauthorizedAccessException(
                            "You can only view your own assigned tickets.");
                    }
                }
                else
                {
                    throw new UnauthorizedAccessException(
                        "You are not authorized to view technician tickets.");
                }
            }

            var tickets = await _ticketRepository
                .GetTechnicianTicketsAsync(technicianId);

            return tickets.Select(MapToDto);
        }

        // Validate and update ticket status.
        public async Task<bool> UpdateTicketStatusAsync(
            int ticketId,
            string changedByUserId,
            bool isAdmin,
            bool isTeamHead,
            bool isTechnician,
            UpdateTicketStatusDto dto)
        {
            var ticket = await _ticketRepository
                .GetTicketWithDetailsAsync(ticketId);

            if (ticket == null)
            {
                return false;
            }

            var newStatus = dto.NewStatus?.Trim();

            if (string.IsNullOrWhiteSpace(newStatus))
            {
                throw new InvalidOperationException(
                    "A new ticket status is required.");
            }

            if (!isAdmin)
            {
                if (isTeamHead || !isTechnician)
                {
                    throw new UnauthorizedAccessException(
                        "Only the assigned Technician or an Admin can update this ticket status.");
                }

                var technician = await _technicianRepository
                    .GetByUserIdAsync(changedByUserId);

                if (technician == null || !ticket.Assignments.Any(a =>
                    a.TechnicianId == technician.TechnicianId &&
                    a.UnassignedAt == null))
                {
                    throw new UnauthorizedAccessException(
                        "Only the Technician currently assigned to this ticket can update it.");
                }

                if (ticket.Status != "Assigned" || newStatus != "InProgress")
                {
                    throw new InvalidOperationException(
                        "Technicians can only start an assigned ticket here. Submit solutions through the solution review workflow.");
                }
            }

            if (!IsValidStatusTransition(ticket.Status, newStatus))
            {
                throw new InvalidOperationException(
                    $"The ticket cannot move from {ticket.Status} to {newStatus}.");
            }

            var previousStatus = ticket.Status;
            var now = DateTime.UtcNow;

            ticket.Status = newStatus;
            ticket.UpdatedAt = now;

            if (newStatus == "Resolved")
            {
                ticket.ResolvedAt = now;
            }
            else if (newStatus == "Closed")
            {
                ticket.ClosedAt = now;
            }
            else if (newStatus == "Reopened")
            {
                ticket.ResolvedAt = null;
                ticket.ClosedAt = null;
            }

            _ticketRepository.Update(ticket);

            var history = new TicketHistory
            {
                TicketId = ticket.TicketId,
                PreviousStatus = previousStatus,
                NewStatus = newStatus,
                ChangedByUserId = changedByUserId,
                Remarks = dto.Remarks,
                ChangedAt = now
            };

            await _historyRepository.AddAsync(history);
            await _historyRepository.SaveChangesAsync();

            return true;
        }

        private async Task EnsureTicketReadAccessAsync(
            Ticket ticket,
            string requesterUserId,
            bool isAdmin,
            bool isTeamHead,
            bool isTechnician,
            bool isCustomer)
        {
            if (isAdmin)
                return;

            if (isTeamHead)
            {
                var teamHead = await _teamHeadRepository
                    .GetByUserIdAsync(requesterUserId);

                if (teamHead?.TeamId == ticket.TeamId)
                    return;
            }
            else if (isTechnician)
            {
                var technician = await _technicianRepository
                    .GetByUserIdAsync(requesterUserId);

                if (technician != null && ticket.Assignments.Any(a =>
                    a.TechnicianId == technician.TechnicianId &&
                    a.UnassignedAt == null))
                {
                    return;
                }
            }
            else if (isCustomer)
            {
                var complaint = await _complaintRepository
                    .GetComplaintWithDetailsAsync(ticket.ComplaintId);

                if (complaint?.Customer?.UserId == requesterUserId)
                    return;
            }

            throw new UnauthorizedAccessException(
                "You are not authorized to view this ticket.");
        }

        private static bool IsValidStatusTransition(
            string currentStatus,
            string newStatus)
        {
            return currentStatus switch
            {
                "Open" => newStatus == "Assigned",

                "Reopened" => newStatus == "Assigned",

                "Assigned" => newStatus == "InProgress",

                "InProgress" => newStatus == "PendingReview",

                "PendingReview" =>
                    newStatus == "Resolved" ||
                    newStatus == "InProgress",

                "Resolved" =>
                    newStatus == "Closed" ||
                    newStatus == "Reopened",

                _ => false
            };
        }

        private static string GenerateTicketNumber()
        {
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var suffix = Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();

            return $"TKT-{timestamp}-{suffix}";
        }

        private static TicketResponseDto MapToDto(Ticket ticket)
        {
            return new TicketResponseDto
            {
                TicketId = ticket.TicketId,
                ComplaintId = ticket.ComplaintId,
                TeamId = ticket.TeamId,
                TicketNumber = ticket.TicketNumber,
                Title = ticket.Title,
                Description = ticket.Description,
                Priority = ticket.Priority,
                Status = ticket.Status,
                CreatedAt = ticket.CreatedAt,
                UpdatedAt = ticket.UpdatedAt,
                ResolvedAt = ticket.ResolvedAt,
                ClosedAt = ticket.ClosedAt,

                Assignments = ticket.Assignments
                    .Select(a => new TicketAssignmentResponseDto
                    {
                        TicketAssignmentId = a.TicketAssignmentId,
                        TechnicianId = a.TechnicianId,
                        TechnicianName =
                            a.Technician?.User?.FullName ?? string.Empty,
                        AssignedByTeamHeadId = a.AssignedByTeamHeadId,
                        TeamHeadName =
                            a.AssignedByTeamHead?.User?.FullName
                            ?? string.Empty,
                        AssignedAt = a.AssignedAt,
                        UnassignedAt = a.UnassignedAt,
                        Remarks = a.Remarks
                    })
                    .ToList(),

                History = ticket.TicketHistories
                    .OrderByDescending(h => h.ChangedAt)
                    .Select(h => new TicketHistoryResponseDto
                    {
                        TicketHistoryId = h.TicketHistoryId,
                        PreviousStatus = h.PreviousStatus,
                        NewStatus = h.NewStatus,
                        ChangedByUserId = h.ChangedByUserId,
                        Remarks = h.Remarks,
                        ChangedAt = h.ChangedAt
                    })
                    .ToList(),

                ComplaintSummary =
                    ticket.Complaint?.ComplaintSummary == null
                    ? null
                    : new TicketSummaryResponseDto
                    {
                        ComplaintSummaryId =
                            ticket.Complaint.ComplaintSummary.ComplaintSummaryId,
                        IssueSummary =
                            ticket.Complaint.ComplaintSummary.IssueSummary,
                        RootCause =
                            ticket.Complaint.ComplaintSummary.RootCause,
                        SuggestedSolution =
                            ticket.Complaint.ComplaintSummary.SuggestedSolution,
                        Priority =
                            ticket.Complaint.ComplaintSummary.Priority,
                        Category =
                            ticket.Complaint.ComplaintSummary.Category,
                        GeneratedAt =
                            ticket.Complaint.ComplaintSummary.GeneratedAt
                    }
            };
        }
    }
}
